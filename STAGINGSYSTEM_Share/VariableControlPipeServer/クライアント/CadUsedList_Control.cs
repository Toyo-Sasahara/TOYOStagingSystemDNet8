using SasaLib.VariableControlPipeServer;
using SasaLib.VariableControlPipeServer.Client;
using System.Runtime.Versioning;
using System.Windows.Forms;
using MethodInvoker = System.Windows.Forms.MethodInvoker;

namespace SasaLib.VariableControlPipeClient
{
    /// <summary>
    /// 各 CAD アドインの TCP ストリームサーバーへ問い合わせを行う一覧コントロール
    /// </summary>
    [SupportedOSPlatform("windows")]
    public partial class CadUsedList_Control : UserControl
    {
        public Action<string> WriteLine;

        public int SleepSec { get; set; } = 120;

        public bool InventorLoopcheckMode;
        public bool AutocadLoopcheckMode;
        public bool AutodeskVaultLoopcheckMode;
        public bool SoliworksLoopcheckMode;
        public bool RegistClientLoopcheckMode;

        /// <summary>接続先ポート（設定で上書き可能。既定は VariableControlPorts）</summary>
        public int InventorPort { get; set; } = VariableControlPorts.Inventor;
        public int AutoCadPort { get; set; } = VariableControlPorts.AutoCad;
        public int AutodeskVaultPort { get; set; } = VariableControlPorts.AutodeskVault;
        public int SolidWorksPort { get; set; } = VariableControlPorts.SolidWorks;
        public int RegistClientPort { get; set; } = VariableControlPorts.RegistClient;

        /// <summary>ハンドシェイク文字列（サーバー側 CommitConfig と一致させる）</summary>
        public string InventorHandShake { get; set; } = "CMDINV";
        public string AutoCadHandShake { get; set; } = "CMDACAD";
        public string AutodeskVaultHandShake { get; set; } = "CMDVLT";
        public string SolidWorksHandShake { get; set; } = "CMDSW";
        public string RegistClientHandShake { get; set; } = "CMDREG";

        /// <summary>通信タイムアウト（ミリ秒）</summary>
        public int TimeoutMs { get; set; } = 1500;

        public List<string> hosts { get; set; } = new List<string>
        {
            "DESK-00600",
            "192.168.1.93", "MPB03",
            "MPC01", "MPC02", "MPC03", "MPC04", "MPC05", "MPC06", "MPC07", "MPC08", "MPC09", "MPC10",
            "MPC11", "MPC12", "MPC13", "MPC14", "MPC15", "MPC16", "MPC17", "MPC18", "MPC19", "MPC20",
            "MPC21", "MPC22", "MPC23", "MPC24", "MPC25", "MPC26", "MPC27", "MPC28",
        };

        /// <summary>
        /// デザイナーでは、引数無しのコンストラクターが必要
        /// </summary>
        public CadUsedList_Control(Action<string> WriteLine = null)
        {
            if (WriteLine == null) WriteLine = DebugConsole.WriteLine;
            this.WriteLine = WriteLine;

            InitializeComponent();

            this.DoubleBuffered = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;

            ValueSetGet_panel.Visible = VariableControlPipeServer.Properties.Settings.Default.ShowSetGetValuePanel;
        }

        private void CadUsedList_Control_Load(object sender, EventArgs e)
        {
            this.WriteLine = ClientLogWrite;

            Host_CheckedListBox_Clear(Inventor_Host_CheckedListBox);
            Host_CheckedListBox_Clear(AutoCad_Host_CheckedListBox);
            Host_CheckedListBox_Clear(AutodeskVault_Host_CheckedListBox);
            Host_CheckedListBox_Clear(SolidWorks_Host_CheckedListBox);
            Host_CheckedListBox_Clear(RegistClient_Host_CheckedListBox);
        }

        private void Host_CheckedListBox_Clear(CheckedListBox checkedListBox)
        {
            checkedListBox.Items.Clear();
            foreach (string h in hosts) checkedListBox.Items.Add(h);
        }

        private void ClientLogWrite(string msg)
        {
            MethodInvoker method = () =>
            {
                try { LogTextBox.AppendText($"{DateTime.Now}:" + msg + "\r\n"); } catch { }
            };
            if (InvokeRequired) { Invoke(method); } else { method(); }
        }

        private void UiInvoke(Action action)
        {
            if (InvokeRequired) { Invoke(action); } else { action(); }
        }

        /// <summary>
        /// 型付きクライアントを生成する
        /// </summary>
        private VariableControlStreamClient CreateClient(string hostname, int port, string handShake)
            => new VariableControlStreamClient(hostname, port, handShake) { TimeoutMs = TimeoutMs };

        // ----------------------------------------------------------------------------------- //
        // 利用状況チェック

        private async Task HostCheckLoopAsync(string label, CheckedListBox listBox, int port, string handShake, Func<bool> loopMode)
        {
            do
            {
                WriteLine($"{label}利用状況ﾁｪｯｸ開始・・");
                Host_CheckedListBox_Clear(listBox);
                await CheckArrivedHostCheckBoxesAsync(listBox, port, handShake);
                WriteLine($"{label}利用状況ﾁｪｯｸ終了。ﾘﾋﾟｰﾄﾓｰﾄﾞ{loopMode()}");

                if (loopMode())
                {
                    await Task.Delay(SleepSec * 1000);
                    WriteLine($"{SleepSec} * 1000 sec経過しました。実行開始");
                }
            }
            while (loopMode());
        }

        private async void Inventor_hostCheck_button_Click(object sender, EventArgs e)
        {
            InventorLoopcheckMode = false;
            await HostCheckLoopAsync("Inventor", Inventor_Host_CheckedListBox, InventorPort, InventorHandShake, () => InventorLoopcheckMode);
        }

        private async void AutoCad_hostCheck_button_Click(object sender, EventArgs e)
        {
            AutocadLoopcheckMode = false;
            await HostCheckLoopAsync("AutoCad", AutoCad_Host_CheckedListBox, AutoCadPort, AutoCadHandShake, () => AutocadLoopcheckMode);
        }

        private async void AutodeskVault_hostCheck_button_Click(object sender, EventArgs e)
        {
            AutodeskVaultLoopcheckMode = false;
            await HostCheckLoopAsync("AutodeskVault", AutodeskVault_Host_CheckedListBox, AutodeskVaultPort, AutodeskVaultHandShake, () => AutodeskVaultLoopcheckMode);
        }

        private async void SolidWorks_hostCheck_button_Click(object sender, EventArgs e)
        {
            SoliworksLoopcheckMode = false;
            await HostCheckLoopAsync("Solidworks", SolidWorks_Host_CheckedListBox, SolidWorksPort, SolidWorksHandShake, () => SoliworksLoopcheckMode);
        }

        private async void RegistClient_hostCheck_button_Click(object sender, EventArgs e)
        {
            RegistClientLoopcheckMode = false;
            await HostCheckLoopAsync("図面承認・登録ツール", RegistClient_Host_CheckedListBox, RegistClientPort, RegistClientHandShake, () => RegistClientLoopcheckMode);
        }

        /// <summary>
        /// 全ホストの疎通をチェックし一覧に反映する
        /// </summary>
        private async Task CheckArrivedHostCheckBoxesAsync(CheckedListBox listBox, int port, string handShake)
        {
            for (int i = 0; i < hosts.Count; i++)
            {
                string result = await Onehost_CheckAsync(hosts[i], port, handShake, WriteLine);
                int idx = i;
                UiInvoke(() =>
                {
                    if (result != null)
                    {
                        listBox.SetItemChecked(idx, true);
                        listBox.Items[idx] = $"〇{hosts[idx]}:{result}";
                    }
                    else
                    {
                        listBox.SetItemChecked(idx, false);
                        listBox.Items[idx] = $"×{hosts[idx]}";
                    }
                });
            }
        }

        /// <summary>
        /// 1 ホストの疎通確認。利用者と起動時刻の文字列を返す（到達不能なら null）
        /// </summary>
        public async Task<string> Onehost_CheckAsync(string hostname, int port, string handShake, Action<string> WriteLine = null)
        {
            if (WriteLine == null) WriteLine = DebugConsole.WriteLine;
            if (string.IsNullOrWhiteSpace(hostname)) throw new ArgumentException("ホスト名が空白です。");

            try
            {
                var client = CreateClient(hostname, port, handShake);
                string userFullName = await client.GetCurrentDomainUserFullNameAsync();
                string startUp;
                try { startUp = await client.GetStartUpDateTimeAsync(); } catch { startUp = null; }

                return startUp != null ? $"{userFullName} | 開始:{startUp}" : $"{userFullName} | 開始時刻不明";
            }
            catch (Exception ex)
            {
                WriteLine($"※Onehost_CheckAsync({hostname}:{port}) {ex.Message}");
                return null;
            }
        }

        // ----------------------------------------------------------------------------------- //
        // CommitConfig 値の取得・設定

        /// <summary>
        /// CommitConfig.Config オブジェクト パラメータ・フィールド値
        /// </summary>
        private async Task CheckCOMMITCONFIG_VAULE(bool setmode, CheckedListBox listBox, int port, string handShake, string paramName, string value)
        {
            if (setmode && (string.IsNullOrWhiteSpace(paramName) || string.IsNullOrWhiteSpace(value)))
            {
                WriteLine("オーダーエラー 入力値が想定外");
                return;
            }

            foreach (int idx in listBox.CheckedIndices.Cast<int>().ToList())
            {
                string hostname = hosts[idx];
                string output;
                try
                {
                    var client = CreateClient(hostname, port, handShake);
                    var info = setmode ? await client.SetValueAsync(paramName, value) : await client.GetValueAsync(paramName);
                    output = $"型({info.TypeName})　, 値：{info.Value}";
                }
                catch (VariableControlException ex)
                {
                    output = $"フィールドまたはパラメータ \"{paramName}\" : {ex.Message}";
                }
                catch (Exception ex)
                {
                    WriteLine($"※{hostname}:{port} {ex.Message}");
                    output = null;
                }

                UiInvoke(() => listBox.Items[idx] = output != null ? $"〇{hostname}:{output}" : $"×{hostname}");
            }
        }

        private async void CommitConfig_GetSet_button_Click(object sender, EventArgs e)
        {
            bool setmode = SetMode_checkBox.Checked;
            string name = CommitConfigParameterName_comboBox.Text;
            string value = CommitConfigValue_comboBox.Text;

            await CheckCOMMITCONFIG_VAULE(setmode, Inventor_Host_CheckedListBox, InventorPort, InventorHandShake, name, value);
            await CheckCOMMITCONFIG_VAULE(setmode, AutoCad_Host_CheckedListBox, AutoCadPort, AutoCadHandShake, name, value);
            await CheckCOMMITCONFIG_VAULE(setmode, AutodeskVault_Host_CheckedListBox, AutodeskVaultPort, AutodeskVaultHandShake, name, value);
            await CheckCOMMITCONFIG_VAULE(setmode, SolidWorks_Host_CheckedListBox, SolidWorksPort, SolidWorksHandShake, name, value);
            await CheckCOMMITCONFIG_VAULE(setmode, RegistClient_Host_CheckedListBox, RegistClientPort, RegistClientHandShake, name, value);
        }

        private void CommitConfigValue_comboBox_TextUpdate(object sender, EventArgs e) { }

        private void panel5_Paint(object sender, PaintEventArgs e) { }

        // ----------------------------------------------------------------------------------- //

        public void AllCheckStart(object sender, EventArgs e, bool repeat = false)
        {
            InventorLoopcheckMode = repeat;
            AutocadLoopcheckMode = repeat;
            SoliworksLoopcheckMode = repeat;

            Inventor_hostCheck_button_Click(sender, e);
            AutoCad_hostCheck_button_Click(sender, e);
            AutodeskVault_hostCheck_button_Click(sender, e);
            SolidWorks_hostCheck_button_Click(sender, e);
            RegistClient_hostCheck_button_Click(sender, e);
        }

        // ----------------------------------------------------------------------------------- //
        // バージョン・ハッシュ調査

        private const string InventorAddinDll = @"C:\ProgramData\Autodesk\Inventor 2025\Addins\TOYOM\InventorTOYOaddinCommit.dll";
        private const string AutoCadAddinDll = @"C:\ProgramData\AutocadTOYOaddin.DNet8\AutocadTOYOaddin.DNet8.dll";
        private const string VaultAddinDll = @"C:\ProgramData\Autodesk\Vault 2025\Extensions\VaultClientTOYOaddin\VaultClientTOYOaddin.dll";
        private const string SolidWorksAddinDll = @"C:\ProgramData\TOYOSOLIDWORKSADDIN\SolidworksTOYOaddinCommit.dll";

        private void CAD_Addin_Version_button_Click(object sender, EventArgs e)
        {
            WriteLine("CAD_Addin_Version_button_Click　調査開始");
            RunVersionOrHashAll(CMDNAME.GetVersionInfo, InventorAddinDll, AutoCadAddinDll, VaultAddinDll, SolidWorksAddinDll);
            Host_CheckedListBox_Clear(RegistClient_Host_CheckedListBox);
        }

        private void SasaLib_Version_button_Click(object sender, EventArgs e)
        {
            WriteLine("SasaLib_Version_button_Click　調査開始");
            RunVersionOrHashAll(CMDNAME.GetVersionInfo,
                @"C:\ProgramData\Autodesk\Inventor 2025\Addins\TOYOM\SasaLibDNet8.dll",
                AutoCadAddinDll, null,
                @"C:\ProgramData\TOYOSOLIDWORKSADDIN\SasaLib.dll");
        }

        private void STAGINGSYSTEM_SHARE_Version_button_Click(object sender, EventArgs e)
        {
            WriteLine("STAGINGSYSTEM_SHARE_Version_button_Click　調査開始");
            RunVersionOrHashAll(CMDNAME.GetVersionInfo,
                @"C:\ProgramData\Autodesk\Inventor addins\TOYOM\InventorTOYOaddinCommit\GenerateTIFFdrawing.dll",
                @"C:\ProgramData\TOYOACADCONNECTOR\GenerateTIFFdrawing.dll", null,
                @"C:\ProgramData\TOYOSOLIDWORKSADDIN\GenerateTIFFdrawing.dll");
        }

        private void CAD_Addin_Hash_Button_Click(object sender, EventArgs e)
        {
            WriteLine("CAD_Addin_Hash_Button_Click　調査開始 MD5値");
            RunVersionOrHashAll(CMDNAME.CheckFileHash, InventorAddinDll, AutoCadAddinDll, null, SolidWorksAddinDll);
        }

        private void SasaLib_Hash_button_Click(object sender, EventArgs e)
        {
            WriteLine("SasaLib_Hash_button_Click　調査開始 MD5値");
            RunVersionOrHashAll(CMDNAME.CheckFileHash,
                @"C:\ProgramData\Autodesk\Inventor 2025\Addins\TOYOM\SasaLibDNet8.dll",
                @"C:\ProgramData\TOYOACADCONNECTOR\SasaLib.dll", null,
                @"C:\ProgramData\TOYOSOLIDWORKSADDIN\SasaLib.dll");
        }

        private void STAGINGSYSTEM_SHARE_Hash_button_Click(object sender, EventArgs e)
        {
            WriteLine("STAGINGSYSTEM_SHARE_Hash_button_Click　調査開始 MD5値");
            RunVersionOrHashAll(CMDNAME.CheckFileHash,
                @"C:\ProgramData\Autodesk\Inventor addins\TOYOM\InventorTOYOaddinCommit\GenerateTIFFdrawing.dll",
                @"C:\ProgramData\TOYOACADCONNECTOR\GenerateTIFFdrawing.dll", null,
                @"C:\ProgramData\TOYOSOLIDWORKSADDIN\GenerateTIFFdrawing.dll");
        }

        private void FileHash_button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CheckFileHash_target_fullfilename_textBox.Text)) return;

            CheckFileHash_target_fullfilename_textBox.Text = CheckFileHash_target_fullfilename_textBox.Text.Trim('"');
            string path = CheckFileHash_target_fullfilename_textBox.Text;
            WriteLine($"FileHash_button_Click　調査開始 {path} の MD5値");
            RunVersionOrHashAll(CMDNAME.CheckFileHash, path, path, null, path, clearList: false);
        }

        /// <summary>
        /// 各 CAD の一覧に対しバージョンまたはハッシュ調査を実行する（null のパスはスキップ）
        /// </summary>
        private void RunVersionOrHashAll(string command, string invPath, string acadPath, string vaultPath, string swPath, bool clearList = true)
        {
            InventorLoopcheckMode = AutocadLoopcheckMode = AutodeskVaultLoopcheckMode = SoliworksLoopcheckMode = false;

            if (invPath != null)
            {
                if (clearList) Host_CheckedListBox_Clear(Inventor_Host_CheckedListBox);
                VersionOrHash_Check(Inventor_Host_CheckedListBox, InventorPort, InventorHandShake, invPath, command);
                Inventor_checkfile_textBox.Text = invPath;
            }
            if (acadPath != null)
            {
                if (clearList) Host_CheckedListBox_Clear(AutoCad_Host_CheckedListBox);
                VersionOrHash_Check(AutoCad_Host_CheckedListBox, AutoCadPort, AutoCadHandShake, acadPath, command);
                Autocad_checkfile_textBox.Text = acadPath;
            }
            if (vaultPath != null)
            {
                if (clearList) Host_CheckedListBox_Clear(AutodeskVault_Host_CheckedListBox);
                VersionOrHash_Check(AutodeskVault_Host_CheckedListBox, AutodeskVaultPort, AutodeskVaultHandShake, vaultPath, command);
                AutodeskVault_checkfile_textBox.Text = vaultPath;
            }
            if (swPath != null)
            {
                if (clearList) Host_CheckedListBox_Clear(SolidWorks_Host_CheckedListBox);
                VersionOrHash_Check(SolidWorks_Host_CheckedListBox, SolidWorksPort, SolidWorksHandShake, swPath, command);
                Solidworks_checkfile_textBox.Text = swPath;
            }
        }

        /// <summary>
        /// DLL,EXE ファイルのファイルバージョンまたはハッシュを一覧へ反映する
        /// </summary>
        private async void VersionOrHash_Check(CheckedListBox listBox, int port, string handShake, string fullFileName, string command)
        {
            for (int i = 0; i < hosts.Count; i++)
            {
                string result = await Onehost_VersionOrHash_CheckAsync(hosts[i], port, handShake, fullFileName, command);
                int idx = i;
                UiInvoke(() =>
                {
                    if (result != null)
                    {
                        listBox.SetItemChecked(idx, true);
                        listBox.Items[idx] = $"〇{hosts[idx]}:{result}";
                    }
                    else
                    {
                        listBox.SetItemChecked(idx, false);
                        listBox.Items[idx] = $"×{hosts[idx]}";
                    }
                });
            }
        }

        /// <summary>
        /// 1 ホストのファイルバージョン（GetVersionInfo）または MD5（CheckFileHash）を取得する
        /// </summary>
        public async Task<string> Onehost_VersionOrHash_CheckAsync(string hostname, int port, string handShake, string fullFileName, string command)
        {
            string filename = System.IO.Path.GetFileName(fullFileName);
            try
            {
                var client = CreateClient(hostname, port, handShake);
                if (command == CMDNAME.CheckFileHash)
                {
                    var r = await client.CheckFileHashAsync(fullFileName);
                    return r.Exists ? $"{filename} MD5 {r.Md5}" : $"{filename} みつかりません";
                }
                else
                {
                    var r = await client.GetVersionInfoAsync(fullFileName);
                    return r.Exists ? $"{filename} FileVersion {r.FileVersion}" : $"{filename} みつかりません";
                }
            }
            catch (Exception ex)
            {
                WriteLine($"※Onehost_VersionOrHash_CheckAsync({hostname}:{port}) {ex.Message}");
                return null;
            }
        }

        // ----------------------------------------------------------------------------------- //
        // インストール済みソフトウェア

        private void GetInstalledSoftware_button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SoftwareComponentName_comboBox.Text)) return;

            SoftwareComponentName_comboBox.Text = SoftwareComponentName_comboBox.Text.Trim('"');
            string name = SoftwareComponentName_comboBox.Text;
            WriteLine($"GetInstalledSoftware_button_Click　調査開始 {name} が含まれるインストール済みコンポーネント情報");

            InventorLoopcheckMode = AutocadLoopcheckMode = SoliworksLoopcheckMode = false;

            Host_CheckedListBox_Clear(Inventor_Host_CheckedListBox);
            SoftwareComponentInstalledVersion_Check(Inventor_Host_CheckedListBox, InventorPort, InventorHandShake, name);

            Host_CheckedListBox_Clear(AutoCad_Host_CheckedListBox);
            SoftwareComponentInstalledVersion_Check(AutoCad_Host_CheckedListBox, AutoCadPort, AutoCadHandShake, name);

            Host_CheckedListBox_Clear(SolidWorks_Host_CheckedListBox);
            SoftwareComponentInstalledVersion_Check(SolidWorks_Host_CheckedListBox, SolidWorksPort, SolidWorksHandShake, name);
        }

        private async void SoftwareComponentInstalledVersion_Check(CheckedListBox listBox, int port, string handShake, string softwareName)
        {
            for (int i = 0; i < hosts.Count; i++)
            {
                string hostname = hosts[i];
                string output;
                try
                {
                    var r = await CreateClient(hostname, port, handShake).GetInstalledSoftwareVersionAsync(softwareName);
                    if (r.ExactMatch && r.Items.Count > 0)
                        output = $"\"{r.Items[0].ProductName}\" , Ver \"{r.Items[0].Version}\"";
                    else if (r.Items.Count > 0)
                        output = "候補が複数  " + string.Join(" , ", r.Items.Select(x => $"\"{x.ProductName}\"  VersionString \"{x.Version}\""));
                    else
                        output = $"\"{softwareName}\" はみつかりません";
                }
                catch (Exception ex)
                {
                    WriteLine($"※{hostname}:{port} {ex.Message}");
                    output = null;
                }

                int idx = i;
                UiInvoke(() =>
                {
                    if (output != null)
                    {
                        WriteLine($"{hostname} -> {output}");
                        listBox.SetItemChecked(idx, true);
                        listBox.Items[idx] = $"〇{hostname} {output}";
                    }
                    else
                    {
                        listBox.SetItemChecked(idx, false);
                        listBox.Items[idx] = $"×{hostname}";
                    }
                });
            }
        }

        // ----------------------------------------------------------------------------------- //
        // XML 更新

        private async Task XmlFileTagUpdate1(CheckedListBox listBox, int port, string handShake)
        {
            var indices = listBox.CheckedIndices.Cast<int>().ToList();
            if (indices.Count == 0) return;

            XmlFileFullPath_textBox.Text = XmlFileFullPath_textBox.Text.Trim('"');

            foreach (int idx in indices)
            {
                await Task_XmlFileTagUpdate(hosts[idx], port, handShake, XmlFileFullPath_textBox.Text, CurrentElement_textBox.Text, NewEllement_textbox.Text, SetVaule_textbox.Text);
                await Task.Delay(2000);
            }

            WriteLine("終了");
        }

        /// <summary>
        /// リモートホストの XML ファイルのタグを更新する
        /// </summary>
        private async Task Task_XmlFileTagUpdate(string hostname, int port, string handShake, string xmlPath, string currentElement, string newElement, string value)
        {
            WriteLine($"オーダー先 {hostname}:{port} {xmlPath} {currentElement} {newElement} {value}");
            try
            {
                string r = await CreateClient(hostname, port, handShake).XmlFileTagUpdateAsync(xmlPath, currentElement, newElement, value);
                WriteLine($"XmlFileTagUpdate 結果 = {r}");
            }
            catch (Exception ex)
            {
                WriteLine($"※XmlFileTagUpdate 失敗 {hostname}:{port} {ex.Message}");
            }
        }

        private async void XMLFILEUPDATE_button_Click(object sender, EventArgs e)
        {
            await XmlFileTagUpdate1(Inventor_Host_CheckedListBox, InventorPort, InventorHandShake);
            await XmlFileTagUpdate1(AutoCad_Host_CheckedListBox, AutoCadPort, AutoCadHandShake);
            await XmlFileTagUpdate1(SolidWorks_Host_CheckedListBox, SolidWorksPort, SolidWorksHandShake);
        }

        // ----------------------------------------------------------------------------------- //
        // チェッククリア・パネル表示

        private void Inventor_host_CheckClear_button_Click(object sender, EventArgs e) => Inventor_Host_CheckedListBox.CheckAllCheckBoxes(false);
        private void Autocad_host_CheckClear_button_Click(object sender, EventArgs e) => AutoCad_Host_CheckedListBox.CheckAllCheckBoxes(false);
        private void AutodeskVault_host_CheckClear_button_Click(object sender, EventArgs e) => AutodeskVault_Host_CheckedListBox.CheckAllCheckBoxes(false);
        private void Solidworks_host_CheckClear_button_Click(object sender, EventArgs e) => SolidWorks_Host_CheckedListBox.CheckAllCheckBoxes(false);
        private void RegistClient_Host_CheckClear_button_Click(object sender, EventArgs e) => RegistClient_Host_CheckedListBox.CheckAllCheckBoxes(false);

        private void value_button_Click(object sender, EventArgs e)
        {
            bool show = !VariableControlPipeServer.Properties.Settings.Default.ShowSetGetValuePanel;
            VariableControlPipeServer.Properties.Settings.Default.ShowSetGetValuePanel = show;
            ValueSetGet_panel.Visible = show;
            VariableControlPipeServer.Properties.Settings.Default.Save();
        }

        // ----------------------------------------------------------------------------------- //
        // 単一ホスト調査（Inventor）

        private async void altCheckInvButton_Click(object sender, EventArgs e)
        {
            string result = await Onehost_CheckAsync(ALT_INV_Host_textBox.Text, InventorPort, InventorHandShake, WriteLine);
            WriteLine($"Inventor利用状況ﾁｪｯｸ終了。対象ホスト{ALT_INV_Host_textBox.Text} 【{result}】");
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var result = await Onehost_VersionOrHash_CheckAsync(ALT_INV_Host_textBox.Text, InventorPort, InventorHandShake, InventorAddinDll, CMDNAME.GetVersionInfo);
            WriteLine($"Inventor Toyoアドイン DLL バージョンチェック完了。対象ホスト{ALT_INV_Host_textBox.Text}【{result}】");
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var result = await Onehost_VersionOrHash_CheckAsync(ALT_INV_Host_textBox.Text, InventorPort, InventorHandShake, @"C:\ProgramData\Autodesk\Inventor 2025\Addins\TOYOM\SasaLibDNet8.dll", CMDNAME.GetVersionInfo);
            WriteLine($"Inventor Toyoアドイン DLL バージョンチェック完了。対象ホスト{ALT_INV_Host_textBox.Text}【{result}】");
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var result = await Onehost_VersionOrHash_CheckAsync(ALT_INV_Host_textBox.Text, InventorPort, InventorHandShake, @"C:\ProgramData\Autodesk\Inventor addins\TOYOM\InventorTOYOaddinCommit\GenerateTIFFdrawing.dll", CMDNAME.GetVersionInfo);
            WriteLine($"Inventor Toyoアドイン DLL バージョンチェック完了。対象ホスト{ALT_INV_Host_textBox.Text}【{result}】");
        }

        private void button4_Click(object sender, EventArgs e) { }

        private void Inventor_checkfile_textBox_TextChanged(object sender, EventArgs e) { }
    }
}
