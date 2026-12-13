using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SasaLib.VariableControlPipeServer.Protocol;

namespace SasaLib.VariableControlPipeServer.Client
{
    /// <summary>
    /// サーバーがエラー応答を返した場合の例外
    /// </summary>
    public sealed class VariableControlException : Exception
    {
        public string Command { get; }

        public VariableControlException(string command, string message) : base(message)
        {
            Command = command;
        }
    }

    /// <summary>
    /// 変数制御用 TCP ストリームクライアント（型付き API）
    /// </summary>
    public sealed class VariableControlStreamClient
    {
        /// <summary>接続先ホスト名または IP</summary>
        public string Host { get; }

        /// <summary>接続先ポート</summary>
        public int Port { get; }

        /// <summary>ハンドシェイク文字列</summary>
        public string HandShake { get; }

        /// <summary>接続・送受信タイムアウト [ms]</summary>
        public int TimeoutMs { get; set; } = 3000;

        public VariableControlStreamClient(string host, int port, string handShake)
        {
            Host = string.IsNullOrWhiteSpace(host) ? "localhost" : host.Trim();
            Port = port;
            HandShake = handShake ?? string.Empty;
        }

        /// <summary>要求を 1 往復送信し、成功時の応答を返す（失敗時は例外）</summary>
        public async Task<StreamResponse> SendRawAsync(string command, object payload = null, CancellationToken token = default)
        {
            var req = new StreamRequest
            {
                HandShake = HandShake,
                Command = command,
                Payload = payload == null ? string.Empty : StreamFrame.ToJson(payload),
            };

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
            cts.CancelAfter(TimeoutMs);

            using var client = new TcpClient();
            client.NoDelay = true;
            try
            {
                await client.ConnectAsync(Host, Port, cts.Token).ConfigureAwait(false);
                var stream = client.GetStream();
                await StreamFrame.WriteAsync(stream, req, cts.Token).ConfigureAwait(false);
                var res = await StreamFrame.ReadAsync<StreamResponse>(stream, cts.Token).ConfigureAwait(false);

                if (res == null) throw new VariableControlException(command, "サーバーから応答がありませんでした。");
                if (!string.Equals(res.Id, req.Id, StringComparison.Ordinal))
                    throw new VariableControlException(command, "応答 ID が要求と一致しません。");
                if (!res.Success) throw new VariableControlException(command, res.Error);
                return res;
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested)
            {
                throw new TimeoutException($"{Host}:{Port} への {command} がタイムアウトしました ({TimeoutMs}ms)。");
            }
        }

        private async Task<T> SendAsync<T>(string command, object payload = null, CancellationToken token = default)
        {
            var res = await SendRawAsync(command, payload, token).ConfigureAwait(false);
            return StreamFrame.FromJson<T>(res.Payload);
        }

        /// <summary>疎通確認（成功時 true）</summary>
        public async Task<bool> PingAsync(CancellationToken token = default)
        {
            try
            {
                var r = await SendAsync<StringValueResponse>(CMDNAME.Ping, null, token).ConfigureAwait(false);
                return r != null;
            }
            catch { return false; }
        }

        /// <summary>サーバー起動日時の文字列</summary>
        public async Task<string> GetStartUpDateTimeAsync(CancellationToken token = default)
            => (await SendAsync<StringValueResponse>(CMDNAME.StartUpDateTime, null, token).ConfigureAwait(false))?.Value;

        public Task<MemberValueInfo> GetValueAsync(string name, CancellationToken token = default)
            => SendAsync<MemberValueInfo>(CMDNAME.GetValue, new MemberNameRequest { Name = name }, token);

        public Task<MemberValueInfo> SetValueAsync(string name, string value, CancellationToken token = default)
            => SendAsync<MemberValueInfo>(CMDNAME.SetValue, new SetValueRequest { Name = name, Value = value }, token);

        public Task<MemberListResponse> ListAllValuesAsync(CancellationToken token = default)
            => SendAsync<MemberListResponse>(CMDNAME.ListAllValue, null, token);

        public Task<FileHashResponse> CheckFileHashAsync(string path, CancellationToken token = default)
            => SendAsync<FileHashResponse>(CMDNAME.CheckFileHash, new FilePathRequest { Path = path }, token);

        public Task<FileVersionResponse> GetVersionInfoAsync(string path, CancellationToken token = default)
            => SendAsync<FileVersionResponse>(CMDNAME.GetVersionInfo, new FilePathRequest { Path = path }, token);

        public Task<FileTimeStampResponse> GetFileTimeStampAsync(string path, CancellationToken token = default)
            => SendAsync<FileTimeStampResponse>(CMDNAME.GetFileTimeStamp, new FilePathRequest { Path = path }, token);

        public Task<UserInformationResponse> GetCurrentUserInformationAsync(CancellationToken token = default)
            => SendAsync<UserInformationResponse>(CMDNAME.GetCurrentUserInformation, null, token);

        public async Task<string> GetCurrentUserNameAsync(CancellationToken token = default)
            => (await SendAsync<StringValueResponse>(CMDNAME.GetCurrentUserName, null, token).ConfigureAwait(false))?.Value;

        public async Task<string> GetCurrentUserDomainNameAsync(CancellationToken token = default)
            => (await SendAsync<StringValueResponse>(CMDNAME.GetCurrentUserDomainName, null, token).ConfigureAwait(false))?.Value;

        public async Task<string> GetCurrentDomainUserFullNameAsync(CancellationToken token = default)
            => (await SendAsync<StringValueResponse>(CMDNAME.GetCurrentDomainUserFullName, null, token).ConfigureAwait(false))?.Value;

        /// <summary>WinForms メッセージボックスをサーバー側で表示する（応答待ちのためタイムアウトを延長）</summary>
        public Task<DialogResult> ShowWinFormMessageBoxAsync(string message, string title,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information,
            int autoCloseSeconds = 0, CancellationToken token = default)
            => ShowMessageBoxAsync(CMDNAME.WinFormMessageBox, message, title, buttons, icon, autoCloseSeconds, token);

        /// <summary>CAD 側メッセージボックスをサーバー側で表示する</summary>
        public Task<DialogResult> ShowCadMessageBoxAsync(string message, string title,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information,
            int autoCloseSeconds = 0, CancellationToken token = default)
            => ShowMessageBoxAsync(CMDNAME.CAD_MessageBox, message, title, buttons, icon, autoCloseSeconds, token);

        private async Task<DialogResult> ShowMessageBoxAsync(string command, string message, string title,
            MessageBoxButtons buttons, MessageBoxIcon icon, int autoCloseSeconds, CancellationToken token)
        {
            int saved = TimeoutMs;
            TimeoutMs = Math.Max(saved, (autoCloseSeconds > 0 ? autoCloseSeconds + 10 : 600) * 1000);
            try
            {
                var r = await SendAsync<MessageBoxResponse>(command, new MessageBoxRequest
                {
                    Message = message,
                    Title = title,
                    Buttons = buttons.ToString(),
                    Icon = icon.ToString(),
                    AutoCloseSeconds = autoCloseSeconds,
                }, token).ConfigureAwait(false);
                return Enum.TryParse<DialogResult>(r?.DialogResult, true, out var d) ? d : DialogResult.None;
            }
            finally
            {
                TimeoutMs = saved;
            }
        }

        /// <summary>XML タグ更新（結果文字列を返す）</summary>
        public async Task<string> XmlFileTagUpdateAsync(string path, string currentElement, string newElement, string value, CancellationToken token = default)
        {
            await SendRawAsync(CMDNAME.XmlFileTagUpdate, new XmlTagUpdateRequest
            {
                Path = path,
                CurrentElement = currentElement,
                NewElement = newElement,
                Value = value,
            }, token).ConfigureAwait(false);
            return "OK";
        }

        public Task<InstalledSoftwareResponse> GetInstalledSoftwareVersionAsync(string productName, CancellationToken token = default)
            => SendAsync<InstalledSoftwareResponse>(CMDNAME.GetInstalledSoftwareVersion, new InstalledSoftwareRequest { ProductName = productName }, token);
    }
}
