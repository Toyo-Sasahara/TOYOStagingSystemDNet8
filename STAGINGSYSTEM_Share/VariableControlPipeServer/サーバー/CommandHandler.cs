using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SasaLib.VariableControlPipeServer.Protocol;

namespace SasaLib.VariableControlPipeServer.Server
{
    /// <summary>
    /// CAD 側のメッセージボックス表示用デリゲート
    /// </summary>
    public delegate DialogResult Delegate_MessageBoxShow(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon);

    /// <summary>
    /// 受信した StreamRequest をコマンド別に処理する
    /// </summary>
    public sealed class CommandHandler
    {
        private readonly object _target;
        private readonly Delegate_MessageBoxShow _cadMessageBox;
        private readonly Action<string> _log;
        private readonly DateTime _startUp;

        public CommandHandler(object target, Delegate_MessageBoxShow cadMessageBox, Action<string> log, DateTime startUp)
        {
            _target = target;
            _cadMessageBox = cadMessageBox;
            _log = log;
            _startUp = startUp;
        }

        /// <summary>コマンド実行</summary>
        public StreamResponse Execute(StreamRequest req)
        {
            try
            {
                switch (req.Command)
                {
                    case CMDNAME.Ping:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(new StringValueResponse { Value = "Pong" }));

                    case CMDNAME.StartUpDateTime:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(new StringValueResponse { Value = _startUp.ToString("o") }));

                    case CMDNAME.GetValue:
                        {
                            var p = Payload<MemberNameRequest>(req);
                            return StreamResponse.Ok(req, StreamFrame.ToJson(MemberAccessor.Get(RequireTarget(), p.Name)));
                        }
                    case CMDNAME.SetValue:
                        {
                            var p = Payload<SetValueRequest>(req);
                            var r = MemberAccessor.Set(RequireTarget(), p.Name, p.Value);
                            _log?.Invoke($"SetValue {p.Name} = {p.Value}");
                            return StreamResponse.Ok(req, StreamFrame.ToJson(r));
                        }
                    case CMDNAME.ListAllValue:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(MemberAccessor.List(RequireTarget())));

                    case CMDNAME.CheckFileHash:
                        {
                            var p = Payload<FilePathRequest>(req);
                            var exists = File.Exists(p.Path);
                            return StreamResponse.Ok(req, StreamFrame.ToJson(new FileHashResponse
                            {
                                Path = p.Path,
                                Exists = exists,
                                Md5 = exists ? FileFolder.GetMD5FileHash(p.Path) : string.Empty,
                            }));
                        }
                    case CMDNAME.GetVersionInfo:
                        {
                            var p = Payload<FilePathRequest>(req);
                            var exists = File.Exists(p.Path);
                            var r = new FileVersionResponse { Path = p.Path, Exists = exists };
                            if (exists)
                            {
                                var v = FileVersionInfo.GetVersionInfo(p.Path);
                                r.FileVersion = v.FileVersion ?? string.Empty;
                                r.ProductVersion = v.ProductVersion ?? string.Empty;
                                r.ProductName = v.ProductName ?? string.Empty;
                                r.Description = v.FileDescription ?? string.Empty;
                            }
                            return StreamResponse.Ok(req, StreamFrame.ToJson(r));
                        }
                    case CMDNAME.GetFileTimeStamp:
                        {
                            var p = Payload<FilePathRequest>(req);
                            var exists = File.Exists(p.Path);
                            var r = new FileTimeStampResponse { Path = p.Path, Exists = exists };
                            if (exists)
                            {
                                r.CreationTime = File.GetCreationTime(p.Path);
                                r.LastWriteTime = File.GetLastWriteTime(p.Path);
                                r.LastAccessTime = File.GetLastAccessTime(p.Path);
                            }
                            return StreamResponse.Ok(req, StreamFrame.ToJson(r));
                        }

                    case CMDNAME.GetCurrentUserInformation:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(UserInfo()));
                    case CMDNAME.GetCurrentUserName:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(new StringValueResponse { Value = Environment.UserName }));
                    case CMDNAME.GetCurrentUserDomainName:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(new StringValueResponse { Value = Environment.UserDomainName }));
                    case CMDNAME.GetCurrentDomainUserFullName:
                        return StreamResponse.Ok(req, StreamFrame.ToJson(new StringValueResponse { Value = $"{Environment.UserDomainName}\\{Environment.UserName}" }));

                    case CMDNAME.WinFormMessageBox:
                        {
                            var p = Payload<MessageBoxRequest>(req);
                            var result = ShowWinFormMessageBox(p);
                            return StreamResponse.Ok(req, StreamFrame.ToJson(new MessageBoxResponse { DialogResult = result.ToString() }));
                        }
                    case CMDNAME.CAD_MessageBox:
                        {
                            if (_cadMessageBox == null) return StreamResponse.Fail(req, "CAD メッセージボックスは未設定です。");
                            var p = Payload<MessageBoxRequest>(req);
                            var result = _cadMessageBox(p.Message, p.Title, ParseEnum(p.Buttons, MessageBoxButtons.OK), ParseEnum(p.Icon, MessageBoxIcon.Information));
                            return StreamResponse.Ok(req, StreamFrame.ToJson(new MessageBoxResponse { DialogResult = result.ToString() }));
                        }

                    case CMDNAME.XmlFileTagUpdate:
                        {
                            var p = Payload<XmlTagUpdateRequest>(req);
                            if (!File.Exists(p.Path)) return StreamResponse.Fail(req, $"ファイルが存在しません: {p.Path}");
                            var ok = XmlModify.XmlTagUpdate(p.Path, p.CurrentElement, p.NewElement, p.Value, _log);
                            return ok ? StreamResponse.Ok(req) : StreamResponse.Fail(req, "XML 更新に失敗しました。");
                        }

                    case CMDNAME.GetInstalledSoftwareVersion:
                        {
                            var p = Payload<InstalledSoftwareRequest>(req);
                            return StreamResponse.Ok(req, StreamFrame.ToJson(FindInstalledSoftware(p.ProductName)));
                        }

                    default:
                        return StreamResponse.Fail(req, $"未対応のコマンドです: {req.Command}");
                }
            }
            catch (Exception ex)
            {
                _log?.Invoke($"CommandHandler 例外 [{req?.Command}]: {ex.Message}");
                return StreamResponse.Fail(req, ex.Message);
            }
        }

        private object RequireTarget()
            => _target ?? throw new InvalidOperationException("操作対象オブジェクトが設定されていません。");

        private static T Payload<T>(StreamRequest req) where T : new()
            => StreamFrame.FromJson<T>(req.Payload) ?? new T();

        private static TEnum ParseEnum<TEnum>(string text, TEnum fallback) where TEnum : struct
            => Enum.TryParse<TEnum>(text, true, out var v) ? v : fallback;

        private static UserInformationResponse UserInfo() => new UserInformationResponse
        {
            UserName = Environment.UserName,
            DomainName = Environment.UserDomainName,
            DomainUserFullName = $"{Environment.UserDomainName}\\{Environment.UserName}",
            MachineName = Environment.MachineName,
        };

        /// <summary>STA スレッド上で WinForms メッセージボックスを表示する</summary>
        private static DialogResult ShowWinFormMessageBox(MessageBoxRequest p)
        {
            var buttons = ParseEnum(p.Buttons, MessageBoxButtons.OK);
            var icon = ParseEnum(p.Icon, MessageBoxIcon.Information);
            DialogResult result = DialogResult.None;

            var th = new Thread(() =>
            {
                if (p.AutoCloseSeconds > 0)
                {
                    using var form = new AutoCloseMessageBoxForm(p.Message, p.Title, buttons, icon) { timeRemaining = p.AutoCloseSeconds };
                    result = form.ShowDialog();
                }
                else
                {
                    result = MessageBox.Show(p.Message, p.Title, buttons, icon);
                }
            });
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
            th.Join();
            return result;
        }

        private static InstalledSoftwareResponse FindInstalledSoftware(string productName)
        {
            var r = new InstalledSoftwareResponse();
            var list = MSIDLL_Utility.GetProductInfo() ?? new List<MSIDLL_Utility.ProductInfo>();
            var name = (productName ?? string.Empty).Trim();

            foreach (var p in list)
            {
                if (string.IsNullOrEmpty(p.ProductName)) continue;
                if (string.Equals(p.ProductName, name, StringComparison.OrdinalIgnoreCase))
                {
                    r.ExactMatch = true;
                    r.Items.Insert(0, new InstalledSoftwareInfo { ProductName = p.ProductName, Version = p.VersionString ?? string.Empty });
                }
                else if (name.Length > 0 && p.ProductName.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    r.Items.Add(new InstalledSoftwareInfo { ProductName = p.ProductName, Version = p.VersionString ?? string.Empty });
                }
            }
            return r;
        }
    }
}
