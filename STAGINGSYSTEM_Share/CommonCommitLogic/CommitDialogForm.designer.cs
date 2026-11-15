#if NETCOREAPP
using CommonCommitLogic.Properties;
using System.Resources;
#endif

namespace CommonCommitLogic
{
    partial class CommitDialogForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommitDialogForm));
            this.panel2 = new System.Windows.Forms.Panel();
            this.Variant_panel2 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.ActiveVariantEnd_abel = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.VariantNumber_MIN_label2 = new System.Windows.Forms.Label();
            this.Variant_panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.VariantOnlyMemo_textBox = new System.Windows.Forms.TextBox();
            this.VariantNumber_Prefix_label = new System.Windows.Forms.Label();
            this.VariantNumber_Suffix_label = new System.Windows.Forms.Label();
            this.Variant_End_Input_label = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.VariantNumber_MAX_label = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.ActiveVariantEnd_textBox = new System.Windows.Forms.TextBox();
            this.VariantNumber_MIN_label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.DrawingTypeTextBox = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.TicketCodeLinkLabel = new System.Windows.Forms.LinkLabel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.TitleBlock_AUTHOR_label = new System.Windows.Forms.Label();
            this.TitleBlock_AUTHORDATE_label = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.TitleBlock_MACHINETYPE_label = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.PanelMaterial = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.TitleBlock_DESIGNER_label = new System.Windows.Forms.Label();
            this.TitleBlock_CHECKDATE_label = new System.Windows.Forms.Label();
            this.PanelCustomer = new System.Windows.Forms.Panel();
            this.lFIRSTCUSTOMERlabe = new System.Windows.Forms.Label();
            this.TitleBlock_CUSTOMER_label = new System.Windows.Forms.Label();
            this.PanelDrawingNumber = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.TitleBlock_REV_textBox = new System.Windows.Forms.TextBox();
            this.PARTNUMBER_CAUTION_label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TitleBlock_PARTNUMBER_linklabel = new System.Windows.Forms.LinkLabel();
            this.TitleBlock_TITLE_label = new System.Windows.Forms.Label();
            this.CadFileWarningIgnore_button = new System.Windows.Forms.Button();
            this.CadFileInformation_label = new System.Windows.Forms.Label();
            this.ArcSuite_groupBox = new System.Windows.Forms.GroupBox();
            this.SameRevWarningIgnore_button = new System.Windows.Forms.Button();
            this.ArcSuiteWarningIgnore_button = new System.Windows.Forms.Button();
            this.ArcSuiteInformation_label = new System.Windows.Forms.Label();
            this.ArcSuiteDrawingShow_button = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.PlotFileCreate_label = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.PaperSizeLabel = new System.Windows.Forms.Label();
            this.ImageRezolutonInfo_label = new System.Windows.Forms.Label();
            this.PreviewButton = new System.Windows.Forms.Button();
            this.Cancel_Button = new System.Windows.Forms.Button();
            this.CommitExecute_Button = new System.Windows.Forms.Button();
            this.COMMITSTART_groupBox = new System.Windows.Forms.GroupBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.NewStreamModeTpPort_textBox = new System.Windows.Forms.TextBox();
            this.NewStreamMode_checkBox = new System.Windows.Forms.CheckBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.ErrorOccurred_Label = new System.Windows.Forms.Label();
            this.StageServerHostLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Printer_Info_button = new System.Windows.Forms.Button();
            this.NumberingInformation_label = new System.Windows.Forms.Label();
            this.NUMBERING_groupBox = new System.Windows.Forms.GroupBox();
            this.NumberingReCheck_button = new System.Windows.Forms.Button();
            this.NumberingWebServer_button = new System.Windows.Forms.Button();
            this.NumberingWarningIgnore_button = new System.Windows.Forms.Button();
            this.CADTITLE_groupBox = new System.Windows.Forms.GroupBox();
            this.CommitPreview_groupBox = new System.Windows.Forms.GroupBox();
            this.panel10 = new System.Windows.Forms.Panel();
            this.label17 = new System.Windows.Forms.Label();
            this.PrinterSel_comboBox = new System.Windows.Forms.ComboBox();
            this.DEBUG_button = new System.Windows.Forms.Button();
            this.TitleFit_button = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.CadFileInformation_groupBox = new System.Windows.Forms.GroupBox();
            this.commitPreviewImage = new CommonCommitLogic.CommitPreviewImage();
            this.panel2.SuspendLayout();
            this.Variant_panel2.SuspendLayout();
            this.Variant_panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel9.SuspendLayout();
            this.PanelMaterial.SuspendLayout();
            this.panel7.SuspendLayout();
            this.PanelCustomer.SuspendLayout();
            this.PanelDrawingNumber.SuspendLayout();
            this.ArcSuite_groupBox.SuspendLayout();
            this.panel3.SuspendLayout();
            this.COMMITSTART_groupBox.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel5.SuspendLayout();
            this.NUMBERING_groupBox.SuspendLayout();
            this.CADTITLE_groupBox.SuspendLayout();
            this.CommitPreview_groupBox.SuspendLayout();
            this.panel10.SuspendLayout();
            this.CadFileInformation_groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.Variant_panel2);
            this.panel2.Controls.Add(this.Variant_panel1);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.panel9);
            this.panel2.Controls.Add(this.PanelMaterial);
            this.panel2.Controls.Add(this.panel7);
            this.panel2.Controls.Add(this.PanelCustomer);
            this.panel2.Controls.Add(this.PanelDrawingNumber);
            this.panel2.Location = new System.Drawing.Point(4, 18);
            this.panel2.Margin = new System.Windows.Forms.Padding(1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(652, 229);
            this.panel2.TabIndex = 14;
            // 
            // Variant_panel2
            // 
            this.Variant_panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Variant_panel2.Controls.Add(this.label15);
            this.Variant_panel2.Controls.Add(this.ActiveVariantEnd_abel);
            this.Variant_panel2.Controls.Add(this.label10);
            this.Variant_panel2.Controls.Add(this.VariantNumber_MIN_label2);
            this.Variant_panel2.Location = new System.Drawing.Point(302, 155);
            this.Variant_panel2.Name = "Variant_panel2";
            this.Variant_panel2.Size = new System.Drawing.Size(127, 69);
            this.Variant_panel2.TabIndex = 84;
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label15.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label15.Location = new System.Drawing.Point(3, 21);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(119, 43);
            this.label15.TabIndex = 43;
            this.label15.Text = "この範囲の図面がすべて更新";
            // 
            // ActiveVariantEnd_abel
            // 
            this.ActiveVariantEnd_abel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ActiveVariantEnd_abel.AutoSize = true;
            this.ActiveVariantEnd_abel.Enabled = false;
            this.ActiveVariantEnd_abel.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ActiveVariantEnd_abel.Location = new System.Drawing.Point(73, 4);
            this.ActiveVariantEnd_abel.Name = "ActiveVariantEnd_abel";
            this.ActiveVariantEnd_abel.Size = new System.Drawing.Size(34, 15);
            this.ActiveVariantEnd_abel.TabIndex = 40;
            this.ActiveVariantEnd_abel.Text = "---";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label10.AutoSize = true;
            this.label10.Enabled = false;
            this.label10.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(44, 4);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(23, 15);
            this.label10.TabIndex = 39;
            this.label10.Text = "～";
            // 
            // VariantNumber_MIN_label2
            // 
            this.VariantNumber_MIN_label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantNumber_MIN_label2.AutoSize = true;
            this.VariantNumber_MIN_label2.Enabled = false;
            this.VariantNumber_MIN_label2.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantNumber_MIN_label2.Location = new System.Drawing.Point(4, 4);
            this.VariantNumber_MIN_label2.Name = "VariantNumber_MIN_label2";
            this.VariantNumber_MIN_label2.Size = new System.Drawing.Size(34, 15);
            this.VariantNumber_MIN_label2.TabIndex = 37;
            this.VariantNumber_MIN_label2.Text = "---";
            // 
            // Variant_panel1
            // 
            this.Variant_panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Variant_panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Variant_panel1.Controls.Add(this.label9);
            this.Variant_panel1.Controls.Add(this.VariantOnlyMemo_textBox);
            this.Variant_panel1.Controls.Add(this.VariantNumber_Prefix_label);
            this.Variant_panel1.Controls.Add(this.VariantNumber_Suffix_label);
            this.Variant_panel1.Controls.Add(this.Variant_End_Input_label);
            this.Variant_panel1.Controls.Add(this.label14);
            this.Variant_panel1.Controls.Add(this.label13);
            this.Variant_panel1.Controls.Add(this.VariantNumber_MAX_label);
            this.Variant_panel1.Controls.Add(this.label11);
            this.Variant_panel1.Controls.Add(this.ActiveVariantEnd_textBox);
            this.Variant_panel1.Controls.Add(this.VariantNumber_MIN_label1);
            this.Variant_panel1.Location = new System.Drawing.Point(302, 89);
            this.Variant_panel1.Name = "Variant_panel1";
            this.Variant_panel1.Size = new System.Drawing.Size(343, 60);
            this.Variant_panel1.TabIndex = 83;
            this.Variant_panel1.VisibleChanged += new System.EventHandler(this.Variant_panel1_VisibleChanged);
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(246, 3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 18);
            this.label9.TabIndex = 47;
            this.label9.Text = "備考・客先";
            // 
            // VariantOnlyMemo_textBox
            // 
            this.VariantOnlyMemo_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantOnlyMemo_textBox.BackColor = System.Drawing.Color.MistyRose;
            this.VariantOnlyMemo_textBox.Font = new System.Drawing.Font("メイリオ", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantOnlyMemo_textBox.Location = new System.Drawing.Point(208, 23);
            this.VariantOnlyMemo_textBox.Name = "VariantOnlyMemo_textBox";
            this.VariantOnlyMemo_textBox.Size = new System.Drawing.Size(129, 31);
            this.VariantOnlyMemo_textBox.TabIndex = 1;
            this.VariantOnlyMemo_textBox.Text = "備考";
            this.VariantOnlyMemo_textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.VariantOnlyMemo_textBox.TextChanged += new System.EventHandler(this.VariantOnlyMemo_textBox_TextChanged);
            this.VariantOnlyMemo_textBox.Enter += new System.EventHandler(this.VariantOnlyMemo_textBox_Enter);
            // 
            // VariantNumber_Prefix_label
            // 
            this.VariantNumber_Prefix_label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantNumber_Prefix_label.AutoSize = true;
            this.VariantNumber_Prefix_label.Enabled = false;
            this.VariantNumber_Prefix_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantNumber_Prefix_label.Location = new System.Drawing.Point(0, 3);
            this.VariantNumber_Prefix_label.Name = "VariantNumber_Prefix_label";
            this.VariantNumber_Prefix_label.Size = new System.Drawing.Size(88, 15);
            this.VariantNumber_Prefix_label.TabIndex = 45;
            this.VariantNumber_Prefix_label.Text = "#########";
            // 
            // VariantNumber_Suffix_label
            // 
            this.VariantNumber_Suffix_label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantNumber_Suffix_label.AutoSize = true;
            this.VariantNumber_Suffix_label.Enabled = false;
            this.VariantNumber_Suffix_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantNumber_Suffix_label.Location = new System.Drawing.Point(197, 3);
            this.VariantNumber_Suffix_label.Name = "VariantNumber_Suffix_label";
            this.VariantNumber_Suffix_label.Size = new System.Drawing.Size(34, 15);
            this.VariantNumber_Suffix_label.TabIndex = 44;
            this.VariantNumber_Suffix_label.Text = "---";
            // 
            // Variant_End_Input_label
            // 
            this.Variant_End_Input_label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Variant_End_Input_label.AutoSize = true;
            this.Variant_End_Input_label.Font = new System.Drawing.Font("メイリオ", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Variant_End_Input_label.ForeColor = System.Drawing.Color.Red;
            this.Variant_End_Input_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Variant_End_Input_label.Location = new System.Drawing.Point(3, 21);
            this.Variant_End_Input_label.Name = "Variant_End_Input_label";
            this.Variant_End_Input_label.Size = new System.Drawing.Size(128, 36);
            this.Variant_End_Input_label.TabIndex = 42;
            this.Variant_End_Input_label.Text = "追加する新規の枝番号\r\n取替範囲の最大枝番号";
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label14.AutoSize = true;
            this.label14.Enabled = false;
            this.label14.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(75, 3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(34, 15);
            this.label14.TabIndex = 41;
            this.label14.Text = " - (";
            // 
            // label13
            // 
            this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label13.AutoSize = true;
            this.label13.Enabled = false;
            this.label13.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(183, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(13, 15);
            this.label13.TabIndex = 40;
            this.label13.Text = ")";
            // 
            // VariantNumber_MAX_label
            // 
            this.VariantNumber_MAX_label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantNumber_MAX_label.AutoSize = true;
            this.VariantNumber_MAX_label.Enabled = false;
            this.VariantNumber_MAX_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantNumber_MAX_label.Location = new System.Drawing.Point(153, 3);
            this.VariantNumber_MAX_label.Name = "VariantNumber_MAX_label";
            this.VariantNumber_MAX_label.Size = new System.Drawing.Size(34, 15);
            this.VariantNumber_MAX_label.TabIndex = 39;
            this.VariantNumber_MAX_label.Text = "---";
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label11.AutoSize = true;
            this.label11.Enabled = false;
            this.label11.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(135, 3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(23, 15);
            this.label11.TabIndex = 38;
            this.label11.Text = "～";
            // 
            // ActiveVariantEnd_textBox
            // 
            this.ActiveVariantEnd_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ActiveVariantEnd_textBox.BackColor = System.Drawing.Color.MistyRose;
            this.ActiveVariantEnd_textBox.Enabled = false;
            this.ActiveVariantEnd_textBox.Font = new System.Drawing.Font("メイリオ", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ActiveVariantEnd_textBox.Location = new System.Drawing.Point(148, 23);
            this.ActiveVariantEnd_textBox.Name = "ActiveVariantEnd_textBox";
            this.ActiveVariantEnd_textBox.Size = new System.Drawing.Size(56, 31);
            this.ActiveVariantEnd_textBox.TabIndex = 0;
            this.ActiveVariantEnd_textBox.Text = "枝番号";
            this.ActiveVariantEnd_textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ActiveVariantEnd_textBox.TextChanged += new System.EventHandler(this.ActiveVariantEnd_textBox_TextChanged);
            this.ActiveVariantEnd_textBox.Enter += new System.EventHandler(this.ActiveVariantEnd_textBox_Enter);
            // 
            // VariantNumber_MIN_label1
            // 
            this.VariantNumber_MIN_label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.VariantNumber_MIN_label1.AutoSize = true;
            this.VariantNumber_MIN_label1.Enabled = false;
            this.VariantNumber_MIN_label1.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.VariantNumber_MIN_label1.Location = new System.Drawing.Point(106, 3);
            this.VariantNumber_MIN_label1.Name = "VariantNumber_MIN_label1";
            this.VariantNumber_MIN_label1.Size = new System.Drawing.Size(34, 15);
            this.VariantNumber_MIN_label1.TabIndex = 36;
            this.VariantNumber_MIN_label1.Text = "---";
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.DrawingTypeTextBox);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Location = new System.Drawing.Point(3, 194);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(297, 30);
            this.panel4.TabIndex = 80;
            // 
            // DrawingTypeTextBox
            // 
            this.DrawingTypeTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DrawingTypeTextBox.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.DrawingTypeTextBox.Location = new System.Drawing.Point(81, 2);
            this.DrawingTypeTextBox.Name = "DrawingTypeTextBox";
            this.DrawingTypeTextBox.ReadOnly = true;
            this.DrawingTypeTextBox.Size = new System.Drawing.Size(211, 23);
            this.DrawingTypeTextBox.TabIndex = 36;
            this.DrawingTypeTextBox.Text = "  --";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(3, 5);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(71, 16);
            this.label12.TabIndex = 35;
            this.label12.Text = "図面種類";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.TicketCodeLinkLabel);
            this.panel1.Location = new System.Drawing.Point(4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(251, 26);
            this.panel1.TabIndex = 78;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(5, 11);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 76;
            this.label4.Text = "チケットコード";
            // 
            // TicketCodeLinkLabel
            // 
            this.TicketCodeLinkLabel.AutoSize = true;
            this.TicketCodeLinkLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TicketCodeLinkLabel.Location = new System.Drawing.Point(76, 11);
            this.TicketCodeLinkLabel.Margin = new System.Windows.Forms.Padding(3);
            this.TicketCodeLinkLabel.Name = "TicketCodeLinkLabel";
            this.TicketCodeLinkLabel.Size = new System.Drawing.Size(143, 12);
            this.TicketCodeLinkLabel.TabIndex = 77;
            this.TicketCodeLinkLabel.TabStop = true;
            this.TicketCodeLinkLabel.Text = "#######################";
            this.TicketCodeLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.TicketCodeLinkLabel_LinkClicked);
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.label3);
            this.panel6.Controls.Add(this.TitleBlock_AUTHOR_label);
            this.panel6.Controls.Add(this.TitleBlock_AUTHORDATE_label);
            this.panel6.Location = new System.Drawing.Point(542, 155);
            this.panel6.Name = "panel6";
            this.panel6.Padding = new System.Windows.Forms.Padding(3);
            this.panel6.Size = new System.Drawing.Size(103, 69);
            this.panel6.TabIndex = 71;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(6, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 12);
            this.label3.TabIndex = 39;
            this.label3.Text = "製図者・製図日";
            // 
            // TitleBlock_AUTHOR_label
            // 
            this.TitleBlock_AUTHOR_label.AutoSize = true;
            this.TitleBlock_AUTHOR_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_AUTHOR_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_AUTHOR_label.Location = new System.Drawing.Point(3, 21);
            this.TitleBlock_AUTHOR_label.Margin = new System.Windows.Forms.Padding(0);
            this.TitleBlock_AUTHOR_label.Name = "TitleBlock_AUTHOR_label";
            this.TitleBlock_AUTHOR_label.Size = new System.Drawing.Size(55, 16);
            this.TitleBlock_AUTHOR_label.TabIndex = 36;
            this.TitleBlock_AUTHOR_label.Text = "作図者";
            // 
            // TitleBlock_AUTHORDATE_label
            // 
            this.TitleBlock_AUTHORDATE_label.AutoSize = true;
            this.TitleBlock_AUTHORDATE_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_AUTHORDATE_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_AUTHORDATE_label.Location = new System.Drawing.Point(3, 48);
            this.TitleBlock_AUTHORDATE_label.Margin = new System.Windows.Forms.Padding(0);
            this.TitleBlock_AUTHORDATE_label.Name = "TitleBlock_AUTHORDATE_label";
            this.TitleBlock_AUTHORDATE_label.Size = new System.Drawing.Size(55, 16);
            this.TitleBlock_AUTHORDATE_label.TabIndex = 37;
            this.TitleBlock_AUTHORDATE_label.Text = "作図日";
            // 
            // panel9
            // 
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel9.Controls.Add(this.TitleBlock_MACHINETYPE_label);
            this.panel9.Controls.Add(this.label7);
            this.panel9.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.panel9.Location = new System.Drawing.Point(142, 35);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(113, 48);
            this.panel9.TabIndex = 75;
            // 
            // TitleBlock_MACHINETYPE_label
            // 
            this.TitleBlock_MACHINETYPE_label.AutoSize = true;
            this.TitleBlock_MACHINETYPE_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_MACHINETYPE_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_MACHINETYPE_label.Location = new System.Drawing.Point(5, 24);
            this.TitleBlock_MACHINETYPE_label.Name = "TitleBlock_MACHINETYPE_label";
            this.TitleBlock_MACHINETYPE_label.Size = new System.Drawing.Size(103, 16);
            this.TitleBlock_MACHINETYPE_label.TabIndex = 43;
            this.TitleBlock_MACHINETYPE_label.Text = "------------";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(5, 3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 27;
            this.label7.Text = "機種名";
            // 
            // PanelMaterial
            // 
            this.PanelMaterial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelMaterial.Controls.Add(this.label8);
            this.PanelMaterial.Controls.Add(this.TitleBlock_MATERIAL_And_MATERIALCODE_label);
            this.PanelMaterial.Location = new System.Drawing.Point(4, 35);
            this.PanelMaterial.Name = "PanelMaterial";
            this.PanelMaterial.Size = new System.Drawing.Size(135, 48);
            this.PanelMaterial.TabIndex = 73;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(3, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 12);
            this.label8.TabIndex = 29;
            this.label8.Text = "材質,CODE";
            // 
            // TitleBlock_MATERIAL_And_MATERIALCODE_label
            // 
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.AutoSize = true;
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.Location = new System.Drawing.Point(3, 24);
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.Name = "TitleBlock_MATERIAL_And_MATERIALCODE_label";
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.Size = new System.Drawing.Size(127, 16);
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.TabIndex = 28;
            this.TitleBlock_MATERIAL_And_MATERIALCODE_label.Text = "---------------";
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel7.Controls.Add(this.label2);
            this.panel7.Controls.Add(this.TitleBlock_DESIGNER_label);
            this.panel7.Controls.Add(this.TitleBlock_CHECKDATE_label);
            this.panel7.Location = new System.Drawing.Point(437, 155);
            this.panel7.Name = "panel7";
            this.panel7.Padding = new System.Windows.Forms.Padding(3);
            this.panel7.Size = new System.Drawing.Size(103, 69);
            this.panel7.TabIndex = 72;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(6, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 12);
            this.label2.TabIndex = 38;
            this.label2.Text = "設計者・製図日";
            // 
            // TitleBlock_DESIGNER_label
            // 
            this.TitleBlock_DESIGNER_label.AutoSize = true;
            this.TitleBlock_DESIGNER_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_DESIGNER_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_DESIGNER_label.Location = new System.Drawing.Point(6, 21);
            this.TitleBlock_DESIGNER_label.Margin = new System.Windows.Forms.Padding(0);
            this.TitleBlock_DESIGNER_label.Name = "TitleBlock_DESIGNER_label";
            this.TitleBlock_DESIGNER_label.Size = new System.Drawing.Size(55, 16);
            this.TitleBlock_DESIGNER_label.TabIndex = 31;
            this.TitleBlock_DESIGNER_label.Text = "設計者";
            // 
            // TitleBlock_CHECKDATE_label
            // 
            this.TitleBlock_CHECKDATE_label.AutoSize = true;
            this.TitleBlock_CHECKDATE_label.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.TitleBlock_CHECKDATE_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_CHECKDATE_label.Location = new System.Drawing.Point(6, 48);
            this.TitleBlock_CHECKDATE_label.Name = "TitleBlock_CHECKDATE_label";
            this.TitleBlock_CHECKDATE_label.Size = new System.Drawing.Size(55, 16);
            this.TitleBlock_CHECKDATE_label.TabIndex = 32;
            this.TitleBlock_CHECKDATE_label.Text = "設計日";
            // 
            // PanelCustomer
            // 
            this.PanelCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PanelCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelCustomer.Controls.Add(this.lFIRSTCUSTOMERlabe);
            this.PanelCustomer.Controls.Add(this.TitleBlock_CUSTOMER_label);
            this.PanelCustomer.Location = new System.Drawing.Point(263, 35);
            this.PanelCustomer.Name = "PanelCustomer";
            this.PanelCustomer.Size = new System.Drawing.Size(382, 48);
            this.PanelCustomer.TabIndex = 74;
            // 
            // lFIRSTCUSTOMERlabe
            // 
            this.lFIRSTCUSTOMERlabe.AutoSize = true;
            this.lFIRSTCUSTOMERlabe.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.lFIRSTCUSTOMERlabe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lFIRSTCUSTOMERlabe.Location = new System.Drawing.Point(5, 27);
            this.lFIRSTCUSTOMERlabe.Name = "lFIRSTCUSTOMERlabe";
            this.lFIRSTCUSTOMERlabe.Size = new System.Drawing.Size(95, 16);
            this.lFIRSTCUSTOMERlabe.TabIndex = 43;
            this.lFIRSTCUSTOMERlabe.Text = "-----------";
            // 
            // TitleBlock_CUSTOMER_label
            // 
            this.TitleBlock_CUSTOMER_label.AutoSize = true;
            this.TitleBlock_CUSTOMER_label.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.TitleBlock_CUSTOMER_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_CUSTOMER_label.Location = new System.Drawing.Point(5, 3);
            this.TitleBlock_CUSTOMER_label.Name = "TitleBlock_CUSTOMER_label";
            this.TitleBlock_CUSTOMER_label.Size = new System.Drawing.Size(29, 12);
            this.TitleBlock_CUSTOMER_label.TabIndex = 27;
            this.TitleBlock_CUSTOMER_label.Text = "顧客";
            // 
            // PanelDrawingNumber
            // 
            this.PanelDrawingNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelDrawingNumber.Controls.Add(this.label16);
            this.PanelDrawingNumber.Controls.Add(this.TitleBlock_REV_textBox);
            this.PanelDrawingNumber.Controls.Add(this.PARTNUMBER_CAUTION_label);
            this.PanelDrawingNumber.Controls.Add(this.label1);
            this.PanelDrawingNumber.Controls.Add(this.TitleBlock_PARTNUMBER_linklabel);
            this.PanelDrawingNumber.Controls.Add(this.TitleBlock_TITLE_label);
            this.PanelDrawingNumber.Location = new System.Drawing.Point(3, 89);
            this.PanelDrawingNumber.Name = "PanelDrawingNumber";
            this.PanelDrawingNumber.Size = new System.Drawing.Size(297, 99);
            this.PanelDrawingNumber.TabIndex = 43;
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(260, 21);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(30, 13);
            this.label16.TabIndex = 80;
            this.label16.Text = "REV";
            // 
            // TitleBlock_REV_textBox
            // 
            this.TitleBlock_REV_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TitleBlock_REV_textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TitleBlock_REV_textBox.Font = new System.Drawing.Font("メイリオ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.TitleBlock_REV_textBox.Location = new System.Drawing.Point(257, 41);
            this.TitleBlock_REV_textBox.Name = "TitleBlock_REV_textBox";
            this.TitleBlock_REV_textBox.ReadOnly = true;
            this.TitleBlock_REV_textBox.Size = new System.Drawing.Size(34, 27);
            this.TitleBlock_REV_textBox.TabIndex = 79;
            this.TitleBlock_REV_textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // PARTNUMBER_CAUTION_label
            // 
            this.PARTNUMBER_CAUTION_label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.PARTNUMBER_CAUTION_label.AutoSize = true;
            this.PARTNUMBER_CAUTION_label.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.PARTNUMBER_CAUTION_label.ForeColor = System.Drawing.Color.Red;
            this.PARTNUMBER_CAUTION_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.PARTNUMBER_CAUTION_label.Location = new System.Drawing.Point(5, 80);
            this.PARTNUMBER_CAUTION_label.Margin = new System.Windows.Forms.Padding(3);
            this.PARTNUMBER_CAUTION_label.Name = "PARTNUMBER_CAUTION_label";
            this.PARTNUMBER_CAUTION_label.Size = new System.Drawing.Size(174, 13);
            this.PARTNUMBER_CAUTION_label.TabIndex = 78;
            this.PARTNUMBER_CAUTION_label.Text = "PARTNUMBER_CAUTION_label";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(4, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 12);
            this.label1.TabIndex = 37;
            this.label1.Text = "タイトル・図面番号";
            // 
            // TitleBlock_PARTNUMBER_linklabel
            // 
            this.TitleBlock_PARTNUMBER_linklabel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TitleBlock_PARTNUMBER_linklabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TitleBlock_PARTNUMBER_linklabel.Font = new System.Drawing.Font("メイリオ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.TitleBlock_PARTNUMBER_linklabel.Location = new System.Drawing.Point(3, 41);
            this.TitleBlock_PARTNUMBER_linklabel.Margin = new System.Windows.Forms.Padding(0);
            this.TitleBlock_PARTNUMBER_linklabel.Name = "TitleBlock_PARTNUMBER_linklabel";
            this.TitleBlock_PARTNUMBER_linklabel.Size = new System.Drawing.Size(248, 27);
            this.TitleBlock_PARTNUMBER_linklabel.TabIndex = 36;
            this.TitleBlock_PARTNUMBER_linklabel.TabStop = true;
            this.TitleBlock_PARTNUMBER_linklabel.Text = "図面番号";
            this.TitleBlock_PARTNUMBER_linklabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TitleBlock_PARTNUMBER_linklabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.PARTNUMBER_linklabel_LinkClicked);
            // 
            // TitleBlock_TITLE_label
            // 
            this.TitleBlock_TITLE_label.AutoSize = true;
            this.TitleBlock_TITLE_label.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.TitleBlock_TITLE_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleBlock_TITLE_label.Location = new System.Drawing.Point(3, 21);
            this.TitleBlock_TITLE_label.Name = "TitleBlock_TITLE_label";
            this.TitleBlock_TITLE_label.Size = new System.Drawing.Size(46, 13);
            this.TitleBlock_TITLE_label.TabIndex = 35;
            this.TitleBlock_TITLE_label.Text = "調査中";
            // 
            // CadFileWarningIgnore_button
            // 
            this.CadFileWarningIgnore_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CadFileWarningIgnore_button.BackColor = System.Drawing.Color.OrangeRed;
            this.CadFileWarningIgnore_button.Font = new System.Drawing.Font("ＭＳ ゴシック", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.CadFileWarningIgnore_button.ForeColor = System.Drawing.Color.Yellow;
            this.CadFileWarningIgnore_button.Location = new System.Drawing.Point(521, 16);
            this.CadFileWarningIgnore_button.Name = "CadFileWarningIgnore_button";
            this.CadFileWarningIgnore_button.Size = new System.Drawing.Size(135, 52);
            this.CadFileWarningIgnore_button.TabIndex = 0;
            this.CadFileWarningIgnore_button.Text = "CADﾌｧｲﾙ名警告";
            this.CadFileWarningIgnore_button.UseVisualStyleBackColor = false;
            this.CadFileWarningIgnore_button.Click += new System.EventHandler(this.CadFileWarningIgnore_button_Click);
            // 
            // CadFileInformation_label
            // 
            this.CadFileInformation_label.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CadFileInformation_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.CadFileInformation_label.ForeColor = System.Drawing.Color.Red;
            this.CadFileInformation_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.CadFileInformation_label.Location = new System.Drawing.Point(8, 16);
            this.CadFileInformation_label.Margin = new System.Windows.Forms.Padding(3);
            this.CadFileInformation_label.Name = "CadFileInformation_label";
            this.CadFileInformation_label.Size = new System.Drawing.Size(507, 53);
            this.CadFileInformation_label.TabIndex = 84;
            this.CadFileInformation_label.Text = "CadFileInformation_label";
            // 
            // ArcSuite_groupBox
            // 
            this.ArcSuite_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ArcSuite_groupBox.Controls.Add(this.SameRevWarningIgnore_button);
            this.ArcSuite_groupBox.Controls.Add(this.ArcSuiteWarningIgnore_button);
            this.ArcSuite_groupBox.Controls.Add(this.ArcSuiteInformation_label);
            this.ArcSuite_groupBox.Controls.Add(this.ArcSuiteDrawingShow_button);
            this.ArcSuite_groupBox.Location = new System.Drawing.Point(9, 761);
            this.ArcSuite_groupBox.Name = "ArcSuite_groupBox";
            this.ArcSuite_groupBox.Size = new System.Drawing.Size(664, 93);
            this.ArcSuite_groupBox.TabIndex = 82;
            this.ArcSuite_groupBox.TabStop = false;
            this.ArcSuite_groupBox.Text = "●ArcSuiteシステム・図面登録済み調査";
            // 
            // SameRevWarningIgnore_button
            // 
            this.SameRevWarningIgnore_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SameRevWarningIgnore_button.BackColor = System.Drawing.Color.OrangeRed;
            this.SameRevWarningIgnore_button.Font = new System.Drawing.Font("ＭＳ ゴシック", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.SameRevWarningIgnore_button.ForeColor = System.Drawing.Color.Yellow;
            this.SameRevWarningIgnore_button.Location = new System.Drawing.Point(521, 49);
            this.SameRevWarningIgnore_button.Name = "SameRevWarningIgnore_button";
            this.SameRevWarningIgnore_button.Size = new System.Drawing.Size(135, 37);
            this.SameRevWarningIgnore_button.TabIndex = 1;
            this.SameRevWarningIgnore_button.Text = "同Rev警告";
            this.SameRevWarningIgnore_button.UseVisualStyleBackColor = false;
            this.SameRevWarningIgnore_button.Click += new System.EventHandler(this.SameRevWarningIgnore_button_Click);
            // 
            // ArcSuiteWarningIgnore_button
            // 
            this.ArcSuiteWarningIgnore_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ArcSuiteWarningIgnore_button.BackColor = System.Drawing.Color.OrangeRed;
            this.ArcSuiteWarningIgnore_button.Font = new System.Drawing.Font("ＭＳ ゴシック", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ArcSuiteWarningIgnore_button.ForeColor = System.Drawing.Color.Yellow;
            this.ArcSuiteWarningIgnore_button.Location = new System.Drawing.Point(521, 15);
            this.ArcSuiteWarningIgnore_button.Name = "ArcSuiteWarningIgnore_button";
            this.ArcSuiteWarningIgnore_button.Size = new System.Drawing.Size(135, 37);
            this.ArcSuiteWarningIgnore_button.TabIndex = 0;
            this.ArcSuiteWarningIgnore_button.Text = "ArcSuite警告";
            this.ArcSuiteWarningIgnore_button.UseVisualStyleBackColor = false;
            this.ArcSuiteWarningIgnore_button.Click += new System.EventHandler(this.ArcSuiteWarningIgnore_button_Click);
            // 
            // ArcSuiteInformation_label
            // 
            this.ArcSuiteInformation_label.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ArcSuiteInformation_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ArcSuiteInformation_label.ForeColor = System.Drawing.Color.Red;
            this.ArcSuiteInformation_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ArcSuiteInformation_label.Location = new System.Drawing.Point(6, 19);
            this.ArcSuiteInformation_label.Margin = new System.Windows.Forms.Padding(3);
            this.ArcSuiteInformation_label.Name = "ArcSuiteInformation_label";
            this.ArcSuiteInformation_label.Size = new System.Drawing.Size(374, 69);
            this.ArcSuiteInformation_label.TabIndex = 82;
            this.ArcSuiteInformation_label.Text = "ArcSuiteInformation_label";
            // 
            // ArcSuiteDrawingShow_button
            // 
            this.ArcSuiteDrawingShow_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ArcSuiteDrawingShow_button.ImageKey = "(なし)";
            this.ArcSuiteDrawingShow_button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ArcSuiteDrawingShow_button.Location = new System.Drawing.Point(384, 15);
            this.ArcSuiteDrawingShow_button.Margin = new System.Windows.Forms.Padding(0);
            this.ArcSuiteDrawingShow_button.Name = "ArcSuiteDrawingShow_button";
            this.ArcSuiteDrawingShow_button.Size = new System.Drawing.Size(134, 52);
            this.ArcSuiteDrawingShow_button.TabIndex = 17;
            this.ArcSuiteDrawingShow_button.Text = "ArcSuiteDrawingShow_button";
            this.ArcSuiteDrawingShow_button.UseVisualStyleBackColor = true;
            this.ArcSuiteDrawingShow_button.Click += new System.EventHandler(this.SearchRegistedArcSuiteDrawing_button_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.PlotFileCreate_label);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.PaperSizeLabel);
            this.panel3.Location = new System.Drawing.Point(6, 270);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(298, 46);
            this.panel3.TabIndex = 79;
            // 
            // PlotFileCreate_label
            // 
            this.PlotFileCreate_label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PlotFileCreate_label.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.PlotFileCreate_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.PlotFileCreate_label.Location = new System.Drawing.Point(5, 27);
            this.PlotFileCreate_label.Margin = new System.Windows.Forms.Padding(3);
            this.PlotFileCreate_label.Name = "PlotFileCreate_label";
            this.PlotFileCreate_label.Size = new System.Drawing.Size(290, 17);
            this.PlotFileCreate_label.TabIndex = 2;
            this.PlotFileCreate_label.Text = "######################################";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS UI Gothic", 9F);
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(5, 9);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "用紙種別";
            // 
            // PaperSizeLabel
            // 
            this.PaperSizeLabel.AutoSize = true;
            this.PaperSizeLabel.Font = new System.Drawing.Font("MS UI Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.PaperSizeLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.PaperSizeLabel.Location = new System.Drawing.Point(64, 4);
            this.PaperSizeLabel.Margin = new System.Windows.Forms.Padding(3);
            this.PaperSizeLabel.Name = "PaperSizeLabel";
            this.PaperSizeLabel.Size = new System.Drawing.Size(58, 24);
            this.PaperSizeLabel.TabIndex = 1;
            this.PaperSizeLabel.Text = "####";
            // 
            // ImageRezolutonInfo_label
            // 
            this.ImageRezolutonInfo_label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ImageRezolutonInfo_label.AutoSize = true;
            this.ImageRezolutonInfo_label.Location = new System.Drawing.Point(11, 249);
            this.ImageRezolutonInfo_label.Name = "ImageRezolutonInfo_label";
            this.ImageRezolutonInfo_label.Size = new System.Drawing.Size(132, 12);
            this.ImageRezolutonInfo_label.TabIndex = 3;
            this.ImageRezolutonInfo_label.Text = "ImageRezolutonInfo_label";
            this.ImageRezolutonInfo_label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PreviewButton
            // 
            this.PreviewButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.PreviewButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.PreviewButton.Location = new System.Drawing.Point(521, 244);
            this.PreviewButton.Margin = new System.Windows.Forms.Padding(0);
            this.PreviewButton.Name = "PreviewButton";
            this.PreviewButton.Size = new System.Drawing.Size(137, 23);
            this.PreviewButton.TabIndex = 1;
            this.PreviewButton.Text = "大きいウィンドウで表示";
            this.PreviewButton.UseVisualStyleBackColor = true;
            this.PreviewButton.Click += new System.EventHandler(this.PreviewButton_Click);
            // 
            // Cancel_Button
            // 
            this.Cancel_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Cancel_Button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Cancel_Button.Location = new System.Drawing.Point(142, 2);
            this.Cancel_Button.Margin = new System.Windows.Forms.Padding(0);
            this.Cancel_Button.Name = "Cancel_Button";
            this.Cancel_Button.Size = new System.Drawing.Size(80, 23);
            this.Cancel_Button.TabIndex = 1;
            this.Cancel_Button.Text = "キャンセル";
            this.Cancel_Button.UseVisualStyleBackColor = true;
            this.Cancel_Button.Click += new System.EventHandler(this.Cancel_Button_Click);
            // 
            // CommitExecute_Button
            // 
            this.CommitExecute_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CommitExecute_Button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.CommitExecute_Button.Location = new System.Drawing.Point(7, 1);
            this.CommitExecute_Button.Margin = new System.Windows.Forms.Padding(0);
            this.CommitExecute_Button.Name = "CommitExecute_Button";
            this.CommitExecute_Button.Size = new System.Drawing.Size(132, 23);
            this.CommitExecute_Button.TabIndex = 0;
            this.CommitExecute_Button.Text = "コミット開始";
            this.CommitExecute_Button.UseVisualStyleBackColor = true;
            this.CommitExecute_Button.Click += new System.EventHandler(this.CommitExecute_Button_Click);
            // 
            // COMMITSTART_groupBox
            // 
            this.COMMITSTART_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.COMMITSTART_groupBox.Controls.Add(this.panel8);
            this.COMMITSTART_groupBox.Controls.Add(this.panel5);
            this.COMMITSTART_groupBox.Controls.Add(this.ErrorOccurred_Label);
            this.COMMITSTART_groupBox.Controls.Add(this.StageServerHostLabel);
            this.COMMITSTART_groupBox.Controls.Add(this.label6);
            this.COMMITSTART_groupBox.Location = new System.Drawing.Point(9, 854);
            this.COMMITSTART_groupBox.Name = "COMMITSTART_groupBox";
            this.COMMITSTART_groupBox.Size = new System.Drawing.Size(664, 63);
            this.COMMITSTART_groupBox.TabIndex = 15;
            this.COMMITSTART_groupBox.TabStop = false;
            // 
            // panel8
            // 
            this.panel8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel8.Controls.Add(this.NewStreamModeTpPort_textBox);
            this.panel8.Controls.Add(this.NewStreamMode_checkBox);
            this.panel8.Enabled = false;
            this.panel8.Location = new System.Drawing.Point(249, 37);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(180, 25);
            this.panel8.TabIndex = 91;
            // 
            // NewStreamModeTpPort_textBox
            // 
            this.NewStreamModeTpPort_textBox.Font = new System.Drawing.Font("Yu Gothic UI", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.NewStreamModeTpPort_textBox.Location = new System.Drawing.Point(101, 5);
            this.NewStreamModeTpPort_textBox.Name = "NewStreamModeTpPort_textBox";
            this.NewStreamModeTpPort_textBox.ReadOnly = true;
            this.NewStreamModeTpPort_textBox.Size = new System.Drawing.Size(69, 18);
            this.NewStreamModeTpPort_textBox.TabIndex = 90;
            // 
            // NewStreamMode_checkBox
            // 
            this.NewStreamMode_checkBox.AutoSize = true;
            this.NewStreamMode_checkBox.Location = new System.Drawing.Point(3, 5);
            this.NewStreamMode_checkBox.Name = "NewStreamMode_checkBox";
            this.NewStreamMode_checkBox.Size = new System.Drawing.Size(92, 16);
            this.NewStreamMode_checkBox.TabIndex = 89;
            this.NewStreamMode_checkBox.TabStop = false;
            this.NewStreamMode_checkBox.Text = "ストリーム通信";
            this.NewStreamMode_checkBox.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.Controls.Add(this.Cancel_Button);
            this.panel5.Controls.Add(this.CommitExecute_Button);
            this.panel5.Location = new System.Drawing.Point(436, 36);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(224, 25);
            this.panel5.TabIndex = 88;
            // 
            // ErrorOccurred_Label
            // 
            this.ErrorOccurred_Label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ErrorOccurred_Label.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ErrorOccurred_Label.ForeColor = System.Drawing.Color.Red;
            this.ErrorOccurred_Label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ErrorOccurred_Label.Location = new System.Drawing.Point(7, 13);
            this.ErrorOccurred_Label.Margin = new System.Windows.Forms.Padding(3);
            this.ErrorOccurred_Label.Name = "ErrorOccurred_Label";
            this.ErrorOccurred_Label.Size = new System.Drawing.Size(651, 19);
            this.ErrorOccurred_Label.TabIndex = 86;
            this.ErrorOccurred_Label.Text = "ErrorOccurred_Label";
            this.ErrorOccurred_Label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // StageServerHostLabel
            // 
            this.StageServerHostLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.StageServerHostLabel.AutoSize = true;
            this.StageServerHostLabel.Font = new System.Drawing.Font("MS UI Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.StageServerHostLabel.Location = new System.Drawing.Point(83, 34);
            this.StageServerHostLabel.Name = "StageServerHostLabel";
            this.StageServerHostLabel.Size = new System.Drawing.Size(132, 24);
            this.StageServerHostLabel.TabIndex = 15;
            this.StageServerHostLabel.Text = "HOSTNAME";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(4, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 12);
            this.label6.TabIndex = 14;
            this.label6.Text = "コミット先ホスト:";
            // 
            // Printer_Info_button
            // 
            this.Printer_Info_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Printer_Info_button.Location = new System.Drawing.Point(277, 2);
            this.Printer_Info_button.Name = "Printer_Info_button";
            this.Printer_Info_button.Size = new System.Drawing.Size(53, 40);
            this.Printer_Info_button.TabIndex = 16;
            this.Printer_Info_button.Text = "印刷機状態";
            this.Printer_Info_button.UseVisualStyleBackColor = true;
            this.Printer_Info_button.Click += new System.EventHandler(this.Printer_Info_button_Click);
            // 
            // NumberingInformation_label
            // 
            this.NumberingInformation_label.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NumberingInformation_label.Font = new System.Drawing.Font("MS UI Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.NumberingInformation_label.ForeColor = System.Drawing.Color.Red;
            this.NumberingInformation_label.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.NumberingInformation_label.Location = new System.Drawing.Point(6, 15);
            this.NumberingInformation_label.Margin = new System.Windows.Forms.Padding(3);
            this.NumberingInformation_label.Name = "NumberingInformation_label";
            this.NumberingInformation_label.Size = new System.Drawing.Size(374, 42);
            this.NumberingInformation_label.TabIndex = 77;
            this.NumberingInformation_label.Text = "NumberingInformation_label";
            // 
            // NUMBERING_groupBox
            // 
            this.NUMBERING_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NUMBERING_groupBox.Controls.Add(this.NumberingReCheck_button);
            this.NUMBERING_groupBox.Controls.Add(this.NumberingWebServer_button);
            this.NUMBERING_groupBox.Controls.Add(this.NumberingWarningIgnore_button);
            this.NUMBERING_groupBox.Controls.Add(this.NumberingInformation_label);
            this.NUMBERING_groupBox.Location = new System.Drawing.Point(9, 689);
            this.NUMBERING_groupBox.Name = "NUMBERING_groupBox";
            this.NUMBERING_groupBox.Size = new System.Drawing.Size(664, 66);
            this.NUMBERING_groupBox.TabIndex = 86;
            this.NUMBERING_groupBox.TabStop = false;
            this.NUMBERING_groupBox.Text = "●採番システム・採番済み調査";
            // 
            // NumberingReCheck_button
            // 
            this.NumberingReCheck_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.NumberingReCheck_button.ImageKey = "(なし)";
            this.NumberingReCheck_button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.NumberingReCheck_button.Location = new System.Drawing.Point(485, 9);
            this.NumberingReCheck_button.Margin = new System.Windows.Forms.Padding(0);
            this.NumberingReCheck_button.Name = "NumberingReCheck_button";
            this.NumberingReCheck_button.Size = new System.Drawing.Size(35, 52);
            this.NumberingReCheck_button.TabIndex = 80;
            this.NumberingReCheck_button.Text = "再ﾁｪｯｸ";
            this.NumberingReCheck_button.UseVisualStyleBackColor = true;
            this.NumberingReCheck_button.Click += new System.EventHandler(this.NumberingReCheck_button_Click);
            // 
            // NumberingWebServer_button
            // 
            this.NumberingWebServer_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.NumberingWebServer_button.ImageKey = "(なし)";
            this.NumberingWebServer_button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.NumberingWebServer_button.Location = new System.Drawing.Point(384, 9);
            this.NumberingWebServer_button.Margin = new System.Windows.Forms.Padding(0);
            this.NumberingWebServer_button.Name = "NumberingWebServer_button";
            this.NumberingWebServer_button.Size = new System.Drawing.Size(100, 52);
            this.NumberingWebServer_button.TabIndex = 79;
            this.NumberingWebServer_button.Text = "NumberingWebServer_button";
            this.NumberingWebServer_button.UseVisualStyleBackColor = true;
            this.NumberingWebServer_button.Click += new System.EventHandler(this.NumberingWebServer_button_Click);
            // 
            // NumberingWarningIgnore_button
            // 
            this.NumberingWarningIgnore_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.NumberingWarningIgnore_button.BackColor = System.Drawing.Color.OrangeRed;
            this.NumberingWarningIgnore_button.Font = new System.Drawing.Font("ＭＳ ゴシック", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.NumberingWarningIgnore_button.ForeColor = System.Drawing.Color.Yellow;
            this.NumberingWarningIgnore_button.Location = new System.Drawing.Point(521, 9);
            this.NumberingWarningIgnore_button.Name = "NumberingWarningIgnore_button";
            this.NumberingWarningIgnore_button.Size = new System.Drawing.Size(135, 52);
            this.NumberingWarningIgnore_button.TabIndex = 0;
            this.NumberingWarningIgnore_button.Text = "採番警告";
            this.NumberingWarningIgnore_button.UseVisualStyleBackColor = false;
            this.NumberingWarningIgnore_button.Click += new System.EventHandler(this.NumberingWarningIgnore_button_Click);
            // 
            // CADTITLE_groupBox
            // 
            this.CADTITLE_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CADTITLE_groupBox.Controls.Add(this.panel2);
            this.CADTITLE_groupBox.Location = new System.Drawing.Point(9, 331);
            this.CADTITLE_groupBox.Margin = new System.Windows.Forms.Padding(0);
            this.CADTITLE_groupBox.Name = "CADTITLE_groupBox";
            this.CADTITLE_groupBox.Size = new System.Drawing.Size(664, 251);
            this.CADTITLE_groupBox.TabIndex = 87;
            this.CADTITLE_groupBox.TabStop = false;
            this.CADTITLE_groupBox.Text = "●コミットする表題欄情報";
            // 
            // CommitPreview_groupBox
            // 
            this.CommitPreview_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CommitPreview_groupBox.Controls.Add(this.panel10);
            this.CommitPreview_groupBox.Controls.Add(this.TitleFit_button);
            this.CommitPreview_groupBox.Controls.Add(this.commitPreviewImage);
            this.CommitPreview_groupBox.Controls.Add(this.ImageRezolutonInfo_label);
            this.CommitPreview_groupBox.Controls.Add(this.panel3);
            this.CommitPreview_groupBox.Controls.Add(this.PreviewButton);
            this.CommitPreview_groupBox.Location = new System.Drawing.Point(9, 3);
            this.CommitPreview_groupBox.Name = "CommitPreview_groupBox";
            this.CommitPreview_groupBox.Size = new System.Drawing.Size(664, 320);
            this.CommitPreview_groupBox.TabIndex = 0;
            this.CommitPreview_groupBox.TabStop = false;
            this.CommitPreview_groupBox.Text = "●ArcSuite登録イメージ   (中央ボタンスクロール 拡大・縮小、ｸﾘｯｸで移動、ﾀﾞﾌﾞﾙｸﾘｯｸでﾘｾｯﾄ)";
            // 
            // panel10
            // 
            this.panel10.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel10.Controls.Add(this.label17);
            this.panel10.Controls.Add(this.PrinterSel_comboBox);
            this.panel10.Controls.Add(this.Printer_Info_button);
            this.panel10.Controls.Add(this.DEBUG_button);
            this.panel10.Location = new System.Drawing.Point(306, 270);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(352, 46);
            this.panel10.TabIndex = 81;
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label17.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(3, 14);
            this.label17.Margin = new System.Windows.Forms.Padding(3);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(53, 16);
            this.label17.TabIndex = 98;
            this.label17.Text = "印刷先";
            // 
            // PrinterSel_comboBox
            // 
            this.PrinterSel_comboBox.AllowDrop = true;
            this.PrinterSel_comboBox.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PrinterSel_comboBox.Items.AddRange(new object[] {
            "PRINTER1.LNK",
            "PRINTER2.LNK",
            "PRINTER3.LNK",
            "PRINTER4.LNK",
            "PRINTER5.LNK",
            "PRINTER6.LNK",
            "PRINTER7.LNK",
            "PRINTER8.LNK"});
            this.PrinterSel_comboBox.Location = new System.Drawing.Point(62, 12);
            this.PrinterSel_comboBox.Name = "PrinterSel_comboBox";
            this.PrinterSel_comboBox.Size = new System.Drawing.Size(209, 20);
            this.PrinterSel_comboBox.TabIndex = 97;
            this.PrinterSel_comboBox.Text = "プリンタ定義を選択";
            // 
            // DEBUG_button
            // 
            this.DEBUG_button.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DEBUG_button.Location = new System.Drawing.Point(332, 2);
            this.DEBUG_button.Name = "DEBUG_button";
            this.DEBUG_button.Size = new System.Drawing.Size(15, 40);
            this.DEBUG_button.TabIndex = 80;
            this.DEBUG_button.UseVisualStyleBackColor = true;
            this.DEBUG_button.Click += new System.EventHandler(this.DEBUG_button_Click);
            // 
            // TitleFit_button
            // 
            this.TitleFit_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TitleFit_button.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.TitleFit_button.Location = new System.Drawing.Point(436, 244);
            this.TitleFit_button.Margin = new System.Windows.Forms.Padding(0);
            this.TitleFit_button.Name = "TitleFit_button";
            this.TitleFit_button.Size = new System.Drawing.Size(84, 23);
            this.TitleFit_button.TabIndex = 0;
            this.TitleFit_button.Text = "全体表示";
            this.TitleFit_button.UseVisualStyleBackColor = true;
            this.TitleFit_button.Click += new System.EventHandler(this.TitleFit_button_Click);
            // 
            // CadFileInformation_groupBox
            // 
            this.CadFileInformation_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CadFileInformation_groupBox.Controls.Add(this.CadFileInformation_label);
            this.CadFileInformation_groupBox.Controls.Add(this.CadFileWarningIgnore_button);
            this.CadFileInformation_groupBox.Location = new System.Drawing.Point(9, 606);
            this.CadFileInformation_groupBox.Name = "CadFileInformation_groupBox";
            this.CadFileInformation_groupBox.Size = new System.Drawing.Size(664, 75);
            this.CadFileInformation_groupBox.TabIndex = 89;
            this.CadFileInformation_groupBox.TabStop = false;
            this.CadFileInformation_groupBox.Text = "●CAD図面ファイル調査";
            // 
            // commitPreviewImage
            // 
            this.commitPreviewImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.commitPreviewImage.DebugMode = false;
            this.commitPreviewImage.ErrorImage = null;
            this.commitPreviewImage.Image = ((System.Drawing.Image)(resources.GetObject("commitPreviewImage.Image")));
            this.commitPreviewImage.Location = new System.Drawing.Point(6, 18);
            this.commitPreviewImage.Margin = new System.Windows.Forms.Padding(1);
            this.commitPreviewImage.Name = "commitPreviewImage";
            this.commitPreviewImage.Size = new System.Drawing.Size(654, 221);
            this.commitPreviewImage.TabIndex = 2;
            // 
            // CommitDialogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(684, 921);
            this.ControlBox = false;
            this.Controls.Add(this.CadFileInformation_groupBox);
            this.Controls.Add(this.COMMITSTART_groupBox);
            this.Controls.Add(this.CommitPreview_groupBox);
            this.Controls.Add(this.CADTITLE_groupBox);
            this.Controls.Add(this.NUMBERING_groupBox);
            this.Controls.Add(this.ArcSuite_groupBox);
            this.MaximumSize = new System.Drawing.Size(700, 960);
            this.Name = "CommitDialogForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "●東陽ﾂｰﾙ コミット最終確認(各種CAD共通版)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CommitDialogForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CommitDialogForm_FormClosed);
            this.Load += new System.EventHandler(this.CommitDialogForm_Load);
            this.panel2.ResumeLayout(false);
            this.Variant_panel2.ResumeLayout(false);
            this.Variant_panel2.PerformLayout();
            this.Variant_panel1.ResumeLayout(false);
            this.Variant_panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.PanelMaterial.ResumeLayout(false);
            this.PanelMaterial.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.PanelCustomer.ResumeLayout(false);
            this.PanelCustomer.PerformLayout();
            this.PanelDrawingNumber.ResumeLayout(false);
            this.PanelDrawingNumber.PerformLayout();
            this.ArcSuite_groupBox.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.COMMITSTART_groupBox.ResumeLayout(false);
            this.COMMITSTART_groupBox.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.NUMBERING_groupBox.ResumeLayout(false);
            this.CADTITLE_groupBox.ResumeLayout(false);
            this.CommitPreview_groupBox.ResumeLayout(false);
            this.CommitPreview_groupBox.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.CadFileInformation_groupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label PaperSizeLabel;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel TicketCodeLinkLabel;
        public System.Windows.Forms.Panel panel6;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label TitleBlock_AUTHOR_label;
        public System.Windows.Forms.Label TitleBlock_AUTHORDATE_label;
        public System.Windows.Forms.Panel panel9;
        public System.Windows.Forms.Label TitleBlock_MACHINETYPE_label;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.Panel PanelMaterial;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.Label TitleBlock_MATERIAL_And_MATERIALCODE_label;
        public System.Windows.Forms.Panel panel7;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label TitleBlock_DESIGNER_label;
        public System.Windows.Forms.Label TitleBlock_CHECKDATE_label;
        public System.Windows.Forms.Panel PanelCustomer;
        public System.Windows.Forms.Label lFIRSTCUSTOMERlabe;
        public System.Windows.Forms.Label TitleBlock_CUSTOMER_label;
        private System.Windows.Forms.Panel PanelDrawingNumber;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel TitleBlock_PARTNUMBER_linklabel;
        public System.Windows.Forms.Label TitleBlock_TITLE_label;
        private System.Windows.Forms.Button PreviewButton;
        private System.Windows.Forms.Button Cancel_Button;
        private System.Windows.Forms.GroupBox COMMITSTART_groupBox;
        private System.Windows.Forms.Label StageServerHostLabel;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.Label NumberingInformation_label;
        private System.Windows.Forms.Button ArcSuiteDrawingShow_button;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox DrawingTypeTextBox;
        public System.Windows.Forms.Label label12;
        public System.Windows.Forms.Label PARTNUMBER_CAUTION_label;
        public System.Windows.Forms.Label PlotFileCreate_label;
        private System.Windows.Forms.GroupBox ArcSuite_groupBox;
        public System.Windows.Forms.Label label11;
        public System.Windows.Forms.Label Variant_End_Input_label;
        public System.Windows.Forms.Label label14;
        public System.Windows.Forms.Label label13;
        internal System.Windows.Forms.Panel Variant_panel1;
        internal System.Windows.Forms.Label VariantNumber_MIN_label1;
        internal System.Windows.Forms.Label VariantNumber_MAX_label;
        internal System.Windows.Forms.Button CommitExecute_Button;
        private System.Windows.Forms.TextBox TitleBlock_REV_textBox;
        public System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button Printer_Info_button;
        public System.Windows.Forms.Label ErrorOccurred_Label;
        private System.Windows.Forms.GroupBox NUMBERING_groupBox;
        public System.Windows.Forms.Label ArcSuiteInformation_label;
        private System.Windows.Forms.Button NumberingWarningIgnore_button;
        private System.Windows.Forms.Button ArcSuiteWarningIgnore_button;
        internal System.Windows.Forms.Button NumberingWebServer_button;
        private System.Windows.Forms.GroupBox CADTITLE_groupBox;
        private System.Windows.Forms.GroupBox CommitPreview_groupBox;
        private System.Windows.Forms.Label ImageRezolutonInfo_label;
        private CommitPreviewImage commitPreviewImage;
        private System.Windows.Forms.Button TitleFit_button;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button CadFileWarningIgnore_button;
        public System.Windows.Forms.Label CadFileInformation_label;
        private System.Windows.Forms.GroupBox CadFileInformation_groupBox;
        private System.Windows.Forms.Button SameRevWarningIgnore_button;
        internal System.Windows.Forms.Label VariantNumber_Suffix_label;
        internal System.Windows.Forms.Label VariantNumber_Prefix_label;
        internal System.Windows.Forms.TextBox ActiveVariantEnd_textBox;
        internal System.Windows.Forms.TextBox VariantOnlyMemo_textBox;
        public System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button NumberingReCheck_button;
        private System.Windows.Forms.Panel Variant_panel2;
        public System.Windows.Forms.Label label15;
        internal System.Windows.Forms.Label ActiveVariantEnd_abel;
        public System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label VariantNumber_MIN_label2;
        private System.Windows.Forms.Button DEBUG_button;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.CheckBox NewStreamMode_checkBox;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.TextBox NewStreamModeTpPort_textBox;
        private System.Windows.Forms.Panel panel10;
        public System.Windows.Forms.Label label17;
        public System.Windows.Forms.ComboBox PrinterSel_comboBox;
    }
}