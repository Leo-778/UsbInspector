namespace UsbInspector
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabNet = new System.Windows.Forms.TabPage();
            this.gridNet = new System.Windows.Forms.DataGridView();
            this.panelNetTop = new System.Windows.Forms.Panel();
            this.chkHasIp = new System.Windows.Forms.CheckBox();
            this.chkConnected = new System.Windows.Forms.CheckBox();
            this.btnCopyRowJson = new System.Windows.Forms.Button();
            this.btnExportNetJson = new System.Windows.Forms.Button();
            this.btnTopology = new System.Windows.Forms.Button();
            this.btnCopyIp = new System.Windows.Forms.Button();
            this.btnDiagnose = new System.Windows.Forms.Button();
            this.btnRefreshNet = new System.Windows.Forms.Button();
            this.btnExportNet = new System.Windows.Forms.Button();
            this.tabUsb = new System.Windows.Forms.TabPage();
            this.gridUsb = new System.Windows.Forms.DataGridView();
            this.panelUsbTop = new System.Windows.Forms.Panel();
            this.btnCopyUsbRowJson = new System.Windows.Forms.Button();
            this.btnExportUsbJson = new System.Windows.Forms.Button();
            this.btnOpenDevMgr = new System.Windows.Forms.Button();
            this.btnRefreshUsb = new System.Windows.Forms.Button();
            this.btnExportUsb = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.tabNet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridNet)).BeginInit();
            this.panelNetTop.SuspendLayout();
            this.tabUsb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsb)).BeginInit();
            this.panelUsbTop.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabNet);
            this.tabControl.Controls.Add(this.tabUsb);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1100, 640);
            this.tabControl.TabIndex = 0;
            // 
            // tabNet
            // 
            this.tabNet.Controls.Add(this.gridNet);
            this.tabNet.Controls.Add(this.panelNetTop);
            this.tabNet.Location = new System.Drawing.Point(4, 26);
            this.tabNet.Name = "tabNet";
            this.tabNet.Padding = new System.Windows.Forms.Padding(3);
            this.tabNet.Size = new System.Drawing.Size(1092, 610);
            this.tabNet.TabIndex = 0;
            this.tabNet.Text = "USB 网络适配器";
            this.tabNet.UseVisualStyleBackColor = true;
            // 
            // gridNet
            // 
            this.gridNet.AllowUserToAddRows = false;
            this.gridNet.AllowUserToDeleteRows = false;
            this.gridNet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridNet.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridNet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridNet.Location = new System.Drawing.Point(3, 50);
            this.gridNet.MultiSelect = false;
            this.gridNet.Name = "gridNet";
            this.gridNet.ReadOnly = true;
            this.gridNet.RowHeadersVisible = false;
            this.gridNet.RowTemplate.Height = 25;
            this.gridNet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridNet.Size = new System.Drawing.Size(1086, 557);
            this.gridNet.TabIndex = 1;
            // 
            // panelNetTop
            // 
            this.panelNetTop.Controls.Add(this.chkHasIp);
            this.panelNetTop.Controls.Add(this.chkConnected);
            this.panelNetTop.Controls.Add(this.btnCopyRowJson);
            this.panelNetTop.Controls.Add(this.btnExportNetJson);
            this.panelNetTop.Controls.Add(this.btnTopology);
            this.panelNetTop.Controls.Add(this.btnCopyIp);
            this.panelNetTop.Controls.Add(this.btnDiagnose);
            this.panelNetTop.Controls.Add(this.btnRefreshNet);
            this.panelNetTop.Controls.Add(this.btnExportNet);
            this.panelNetTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNetTop.Location = new System.Drawing.Point(3, 3);
            this.panelNetTop.Name = "panelNetTop";
            this.panelNetTop.Size = new System.Drawing.Size(1086, 47);
            this.panelNetTop.TabIndex = 0;
            // 
            // chkHasIp
            // 
            this.chkHasIp.AutoSize = true;
            this.chkHasIp.Location = new System.Drawing.Point(985, 13);
            this.chkHasIp.Name = "chkHasIp";
            this.chkHasIp.Size = new System.Drawing.Size(79, 21);
            this.chkHasIp.TabIndex = 8;
            this.chkHasIp.Text = "仅有IP";
            this.chkHasIp.UseVisualStyleBackColor = true;
            this.chkHasIp.CheckedChanged += new System.EventHandler(this.chkFilter_CheckedChanged);
            // 
            // chkConnected
            // 
            this.chkConnected.AutoSize = true;
            this.chkConnected.Location = new System.Drawing.Point(886, 13);
            this.chkConnected.Name = "chkConnected";
            this.chkConnected.Size = new System.Drawing.Size(93, 21);
            this.chkConnected.TabIndex = 7;
            this.chkConnected.Text = "仅已连接";
            this.chkConnected.UseVisualStyleBackColor = true;
            this.chkConnected.CheckedChanged += new System.EventHandler(this.chkFilter_CheckedChanged);
            // 
            // btnCopyRowJson
            // 
            this.btnCopyRowJson.Location = new System.Drawing.Point(734, 9);
            this.btnCopyRowJson.Name = "btnCopyRowJson";
            this.btnCopyRowJson.Size = new System.Drawing.Size(140, 30);
            this.btnCopyRowJson.TabIndex = 6;
            this.btnCopyRowJson.Text = "复制行(JSON)";
            this.btnCopyRowJson.UseVisualStyleBackColor = true;
            this.btnCopyRowJson.Click += new System.EventHandler(this.btnCopyRowJson_Click);
            // 
            // btnExportNetJson
            // 
            this.btnExportNetJson.Location = new System.Drawing.Point(608, 9);
            this.btnExportNetJson.Name = "btnExportNetJson";
            this.btnExportNetJson.Size = new System.Drawing.Size(120, 30);
            this.btnExportNetJson.TabIndex = 5;
            this.btnExportNetJson.Text = "导出 JSON";
            this.btnExportNetJson.UseVisualStyleBackColor = true;
            this.btnExportNetJson.Click += new System.EventHandler(this.btnExportNetJson_Click);
            // 
            // btnTopology
            // 
            this.btnTopology.Location = new System.Drawing.Point(482, 9);
            this.btnTopology.Name = "btnTopology";
            this.btnTopology.Size = new System.Drawing.Size(120, 30);
            this.btnTopology.TabIndex = 4;
            this.btnTopology.Text = "拓扑图";
            this.btnTopology.UseVisualStyleBackColor = true;
            this.btnTopology.Click += new System.EventHandler(this.btnTopology_Click);
            // 
            // btnCopyIp
            // 
            this.btnCopyIp.Location = new System.Drawing.Point(356, 9);
            this.btnCopyIp.Name = "btnCopyIp";
            this.btnCopyIp.Size = new System.Drawing.Size(120, 30);
            this.btnCopyIp.TabIndex = 3;
            this.btnCopyIp.Text = "复制 IP";
            this.btnCopyIp.UseVisualStyleBackColor = true;
            this.btnCopyIp.Click += new System.EventHandler(this.btnCopyIp_Click);
            // 
            // btnDiagnose
            // 
            this.btnDiagnose.Location = new System.Drawing.Point(190, 9);
            this.btnDiagnose.Name = "btnDiagnose";
            this.btnDiagnose.Size = new System.Drawing.Size(150, 30);
            this.btnDiagnose.TabIndex = 2;
            this.btnDiagnose.Text = "诊断 (ipconfig /all)";
            this.btnDiagnose.UseVisualStyleBackColor = true;
            this.btnDiagnose.Click += new System.EventHandler(this.btnDiagnose_Click);
            // 
            // btnRefreshNet
            // 
            this.btnRefreshNet.Location = new System.Drawing.Point(12, 9);
            this.btnRefreshNet.Name = "btnRefreshNet";
            this.btnRefreshNet.Size = new System.Drawing.Size(70, 30);
            this.btnRefreshNet.TabIndex = 0;
            this.btnRefreshNet.Text = "刷新";
            this.btnRefreshNet.UseVisualStyleBackColor = true;
            this.btnRefreshNet.Click += new System.EventHandler(this.btnRefreshNet_Click);
            // 
            // btnExportNet
            // 
            this.btnExportNet.Location = new System.Drawing.Point(88, 9);
            this.btnExportNet.Name = "btnExportNet";
            this.btnExportNet.Size = new System.Drawing.Size(70, 30);
            this.btnExportNet.TabIndex = 1;
            this.btnExportNet.Text = "导出 CSV";
            this.btnExportNet.UseVisualStyleBackColor = true;
            this.btnExportNet.Click += new System.EventHandler(this.btnExportNet_Click);
            // 
            // tabUsb
            // 
            this.tabUsb.Controls.Add(this.gridUsb);
            this.tabUsb.Controls.Add(this.panelUsbTop);
            this.tabUsb.Location = new System.Drawing.Point(4, 26);
            this.tabUsb.Name = "tabUsb";
            this.tabUsb.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsb.Size = new System.Drawing.Size(1092, 610);
            this.tabUsb.TabIndex = 1;
            this.tabUsb.Text = "USB 非网络设备";
            this.tabUsb.UseVisualStyleBackColor = true;
            // 
            // gridUsb
            // 
            this.gridUsb.AllowUserToAddRows = false;
            this.gridUsb.AllowUserToDeleteRows = false;
            this.gridUsb.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsb.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridUsb.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsb.Location = new System.Drawing.Point(3, 50);
            this.gridUsb.MultiSelect = false;
            this.gridUsb.Name = "gridUsb";
            this.gridUsb.ReadOnly = true;
            this.gridUsb.RowHeadersVisible = false;
            this.gridUsb.RowTemplate.Height = 25;
            this.gridUsb.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsb.Size = new System.Drawing.Size(1086, 557);
            this.gridUsb.TabIndex = 1;
            // 
            // panelUsbTop
            // 
            this.panelUsbTop.Controls.Add(this.btnCopyUsbRowJson);
            this.panelUsbTop.Controls.Add(this.btnExportUsbJson);
            this.panelUsbTop.Controls.Add(this.btnOpenDevMgr);
            this.panelUsbTop.Controls.Add(this.btnRefreshUsb);
            this.panelUsbTop.Controls.Add(this.btnExportUsb);
            this.panelUsbTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUsbTop.Location = new System.Drawing.Point(3, 3);
            this.panelUsbTop.Name = "panelUsbTop";
            this.panelUsbTop.Size = new System.Drawing.Size(1086, 47);
            this.panelUsbTop.TabIndex = 0;
            // 
            // btnCopyUsbRowJson
            // 
            this.btnCopyUsbRowJson.Location = new System.Drawing.Point(464, 9);
            this.btnCopyUsbRowJson.Name = "btnCopyUsbRowJson";
            this.btnCopyUsbRowJson.Size = new System.Drawing.Size(140, 30);
            this.btnCopyUsbRowJson.TabIndex = 4;
            this.btnCopyUsbRowJson.Text = "复制行(JSON)";
            this.btnCopyUsbRowJson.UseVisualStyleBackColor = true;
            this.btnCopyUsbRowJson.Click += new System.EventHandler(this.btnCopyUsbRowJson_Click);
            // 
            // btnExportUsbJson
            // 
            this.btnExportUsbJson.Location = new System.Drawing.Point(338, 9);
            this.btnExportUsbJson.Name = "btnExportUsbJson";
            this.btnExportUsbJson.Size = new System.Drawing.Size(120, 30);
            this.btnExportUsbJson.TabIndex = 3;
            this.btnExportUsbJson.Text = "导出 JSON";
            this.btnExportUsbJson.UseVisualStyleBackColor = true;
            this.btnExportUsbJson.Click += new System.EventHandler(this.btnExportUsbJson_Click);
            // 
            // btnOpenDevMgr
            // 
            this.btnOpenDevMgr.Location = new System.Drawing.Point(170, 9);
            this.btnOpenDevMgr.Name = "btnOpenDevMgr";
            this.btnOpenDevMgr.Size = new System.Drawing.Size(150, 30);
            this.btnOpenDevMgr.TabIndex = 2;
            this.btnOpenDevMgr.Text = "打开设备管理器";
            this.btnOpenDevMgr.UseVisualStyleBackColor = true;
            this.btnOpenDevMgr.Click += new System.EventHandler(this.btnOpenDevMgr_Click);
            // 
            // btnRefreshUsb
            // 
            this.btnRefreshUsb.Location = new System.Drawing.Point(12, 9);
            this.btnRefreshUsb.Name = "btnRefreshUsb";
            this.btnRefreshUsb.Size = new System.Drawing.Size(70, 30);
            this.btnRefreshUsb.TabIndex = 0;
            this.btnRefreshUsb.Text = "刷新";
            this.btnRefreshUsb.UseVisualStyleBackColor = true;
            this.btnRefreshUsb.Click += new System.EventHandler(this.btnRefreshUsb_Click);
            // 
            // btnExportUsb
            // 
            this.btnExportUsb.Location = new System.Drawing.Point(88, 9);
            this.btnExportUsb.Name = "btnExportUsb";
            this.btnExportUsb.Size = new System.Drawing.Size(70, 30);
            this.btnExportUsb.TabIndex = 1;
            this.btnExportUsb.Text = "导出 CSV";
            this.btnExportUsb.UseVisualStyleBackColor = true;
            this.btnExportUsb.Click += new System.EventHandler(this.btnExportUsb_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 618);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStatus
            // 
            this.toolStatus.Name = "toolStatus";
            this.toolStatus.Size = new System.Drawing.Size(80, 17);
            this.toolStatus.Text = "Ready";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 540);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "USB Inspector - 网络与非网络设备查看器";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabNet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridNet)).EndInit();
            this.panelNetTop.ResumeLayout(false);
            this.panelNetTop.PerformLayout();
            this.tabUsb.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsb)).EndInit();
            this.panelUsbTop.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabNet;
        private System.Windows.Forms.TabPage tabUsb;
        private System.Windows.Forms.DataGridView gridNet;
        private System.Windows.Forms.Panel panelNetTop;
        private System.Windows.Forms.Button btnRefreshNet;
        private System.Windows.Forms.Button btnExportNet;
        private System.Windows.Forms.DataGridView gridUsb;
        private System.Windows.Forms.Panel panelUsbTop;
        private System.Windows.Forms.Button btnRefreshUsb;
        private System.Windows.Forms.Button btnExportUsb;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStatus;
        private System.Windows.Forms.Button btnOpenDevMgr;
        private System.Windows.Forms.Button btnDiagnose;
        private System.Windows.Forms.Button btnCopyIp;
        private System.Windows.Forms.Button btnTopology;
        private System.Windows.Forms.Button btnExportNetJson;
        private System.Windows.Forms.Button btnCopyRowJson;
        private System.Windows.Forms.CheckBox chkConnected;
        private System.Windows.Forms.CheckBox chkHasIp;
        private System.Windows.Forms.Button btnExportUsbJson;
        private System.Windows.Forms.Button btnCopyUsbRowJson;
    }
}