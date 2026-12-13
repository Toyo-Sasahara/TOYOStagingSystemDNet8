namespace SasaLib.VariableControlPipeServer
{
    /// <summary>
    /// TCP ストリーム通信で使用するコマンド名の定義
    /// </summary>
    public static class CMDNAME
    {
        public const string Ping = "Ping";
        public const string GetValue = "GetValue";
        public const string SetValue = "SetValue";
        public const string ListAllValue = "ListAllValue";
        public const string WinFormMessageBox = "WinFormMessageBox";
        public const string CAD_MessageBox = "CAD_MessageBox";
        public const string CheckFileHash = "CheckFileHash";
        public const string GetVersionInfo = "GetVersionInfo";
        public const string GetCurrentUserInformation = "GetCurrentUserInformation";
        public const string GetCurrentUserName = "GetCurrentUserName";
        public const string GetCurrentUserDomainName = "GetCurrentUserDomainName";
        public const string GetCurrentDomainUserFullName = "GetCurrentDomainUserFullName";
        public const string GetFileTimeStamp = "GetFileTimeStamp";
        public const string XmlFileTagUpdate = "XmlFileTagUpdate";
        public const string GetInstalledSoftwareVersion = "GetInstalledSoftwareVersion";
        public const string StartUpDateTime = "StartUpDateTime";
    }

    /// <summary>
    /// CAD 種別ごとの既定 TCP ポート（設定で上書き可能）
    /// </summary>
    public static class VariableControlPorts
    {
        public const int Inventor = 12348;
        public const int AutoCad = 12349;
        public const int AutodeskVault = 12350;
        public const int SolidWorks = 12351;
        public const int RegistClient = 12352;

        /// <summary>
        /// CAD 名称から既定ポートを取得する
        /// </summary>
        public static int FromName(string cadName)
        {
            switch ((cadName ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "INVENTOR": return Inventor;
                case "AUTOCAD": return AutoCad;
                case "VAULT":
                case "AUTODESKVAULT": return AutodeskVault;
                case "SOLIDWORKS": return SolidWorks;
                case "REGISTCLIENT": return RegistClient;
                default: return Inventor;
            }
        }
    }
}
