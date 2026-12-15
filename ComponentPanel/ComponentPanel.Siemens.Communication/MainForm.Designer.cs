namespace ComponentPanel.Siemens.Communication
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Ms_Menu = new System.Windows.Forms.MenuStrip();
            this.Tsmi_Ouc = new System.Windows.Forms.ToolStripMenuItem();
            this.Tsmi_S7 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.Tssi_Tip = new System.Windows.Forms.ToolStripStatusLabel();
            this.Tspb_Progress = new System.Windows.Forms.ToolStripProgressBar();
            this.Ms_Menu.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Ms_Menu
            // 
            this.Ms_Menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tsmi_Ouc,
            this.Tsmi_S7});
            this.Ms_Menu.Location = new System.Drawing.Point(0, 0);
            this.Ms_Menu.Name = "Ms_Menu";
            this.Ms_Menu.Size = new System.Drawing.Size(902, 25);
            this.Ms_Menu.TabIndex = 0;
            this.Ms_Menu.Text = "menuStrip1";
            // 
            // Tsmi_Ouc
            // 
            this.Tsmi_Ouc.Name = "Tsmi_Ouc";
            this.Tsmi_Ouc.Size = new System.Drawing.Size(104, 21);
            this.Tsmi_Ouc.Text = "开放式用户通信";
            this.Tsmi_Ouc.Click += new System.EventHandler(this.Tsmi_Ouc_Click);
            // 
            // Tsmi_S7
            // 
            this.Tsmi_S7.Name = "Tsmi_S7";
            this.Tsmi_S7.Size = new System.Drawing.Size(82, 21);
            this.Tsmi_S7.Text = "S7协议通信";
            this.Tsmi_S7.Click += new System.EventHandler(this.Tsmi_S7_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tssi_Tip,
            this.Tspb_Progress});
            this.statusStrip1.Location = new System.Drawing.Point(0, 700);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(902, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // Tssi_Tip
            // 
            this.Tssi_Tip.Margin = new System.Windows.Forms.Padding(15, 3, 0, 2);
            this.Tssi_Tip.Name = "Tssi_Tip";
            this.Tssi_Tip.Size = new System.Drawing.Size(739, 17);
            this.Tssi_Tip.Spring = true;
            this.Tssi_Tip.Text = "准备就绪";
            this.Tssi_Tip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Tspb_Progress
            // 
            this.Tspb_Progress.Name = "Tspb_Progress";
            this.Tspb_Progress.Size = new System.Drawing.Size(100, 16);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(902, 722);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.Ms_Menu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.Ms_Menu;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "西门子PLC通讯";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Ms_Menu.ResumeLayout(false);
            this.Ms_Menu.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip Ms_Menu;
        private System.Windows.Forms.ToolStripMenuItem Tsmi_Ouc;
        private System.Windows.Forms.ToolStripMenuItem Tsmi_S7;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel Tssi_Tip;
        private System.Windows.Forms.ToolStripProgressBar Tspb_Progress;
    }
}

