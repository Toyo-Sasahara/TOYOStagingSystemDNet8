using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using SasaLib.VariableControlPipeServer.Protocol;

namespace SasaLib.VariableControlPipeServer.Server
{
    /// <summary>
    /// 変数制御用 TCP ストリームサーバー（1 接続 1 Request/Response）
    /// </summary>
    public sealed class VariableControlStreamServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly CommandHandler _handler;
        private readonly string _handShake;
        private readonly Action<string> _log;
        private CancellationTokenSource _cts;
        private Task _acceptTask;

        /// <summary>待ち受けポート</summary>
        public int Port { get; }

        /// <summary>サーバー起動日時</summary>
        public DateTime StartUpDateTime { get; } = DateTime.Now;

        /// <summary>稼働中か</summary>
        public bool IsRunning => _cts != null && !_cts.IsCancellationRequested;

        public VariableControlStreamServer(object targetObject, int port, string handShake,
            Delegate_MessageBoxShow cadMessageBox = null, Action<string> log = null, IPAddress listenAddress = null)
        {
            Port = port;
            _handShake = handShake ?? string.Empty;
            _log = log;
            _handler = new CommandHandler(targetObject, cadMessageBox, log, StartUpDateTime);
            _listener = new TcpListener(listenAddress ?? IPAddress.Loopback, port);
        }

        /// <summary>待ち受け開始</summary>
        public void Start()
        {
            if (IsRunning) return;
            _cts = new CancellationTokenSource();
            _listener.Start();
            _log?.Invoke($"VariableControlStreamServer 起動 Port={Port} HandShake={_handShake}");
            _acceptTask = Task.Run(() => AcceptLoopAsync(_cts.Token));
        }

        /// <summary>待ち受け停止</summary>
        public void Stop()
        {
            if (_cts == null) return;
            try
            {
                _cts.Cancel();
                _listener.Stop();
                _acceptTask?.Wait(1000);
            }
            catch { /* 停止時の例外は無視 */ }
            finally
            {
                _cts.Dispose();
                _cts = null;
                _log?.Invoke($"VariableControlStreamServer 停止 Port={Port}");
            }
        }

        public void Dispose() => Stop();

        private async Task AcceptLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await _listener.AcceptTcpClientAsync(token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) when (token.IsCancellationRequested) { break; }
                catch (Exception ex)
                {
                    _log?.Invoke($"Accept 例外: {ex.Message}");
                    continue;
                }

                _ = Task.Run(() => HandleClientAsync(client, token), token);
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            using (client)
            {
                try
                {
                    client.ReceiveTimeout = 30000;
                    client.SendTimeout = 30000;
                    var stream = client.GetStream();

                    var req = await StreamFrame.ReadAsync<StreamRequest>(stream, token).ConfigureAwait(false);
                    if (req == null) return;

                    StreamResponse res;
                    if (!string.Equals(req.HandShake, _handShake, StringComparison.Ordinal))
                    {
                        _log?.Invoke($"ハンドシェイク不一致 From={client.Client.RemoteEndPoint} Recv={req.HandShake}");
                        res = StreamResponse.Fail(req, "ハンドシェイク文字列が一致しません。");
                    }
                    else
                    {
                        res = _handler.Execute(req);
                    }

                    await StreamFrame.WriteAsync(stream, res, token).ConfigureAwait(false);
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    _log?.Invoke($"クライアント処理例外: {ex.Message}");
                }
            }
        }
    }
}
