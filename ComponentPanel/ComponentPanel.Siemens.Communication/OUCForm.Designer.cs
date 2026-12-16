namespace ComponentPanel.Siemens.Communication
{
    partial class OUCForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OUCForm));
            this.Gb_Config = new System.Windows.Forms.GroupBox();
            this.Btn_DisConnect = new System.Windows.Forms.Button();
            this.Btn_Connect = new System.Windows.Forms.Button();
            this.Tb_Port = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Tb_IP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Gb_Data = new System.Windows.Forms.GroupBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.textBox32 = new System.Windows.Forms.TextBox();
            this.textBox29 = new System.Windows.Forms.TextBox();
            this.textBox26 = new System.Windows.Forms.TextBox();
            this.textBox23 = new System.Windows.Forms.TextBox();
            this.textBox20 = new System.Windows.Forms.TextBox();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox31 = new System.Windows.Forms.TextBox();
            this.textBox30 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox28 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.textBox25 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.textBox24 = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.textBox22 = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBox21 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox19 = new System.Windows.Forms.TextBox();
            this.textBox18 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.textBox15 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Gb_Write = new System.Windows.Forms.GroupBox();
            this.Lb_Message = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.Btn_Write = new System.Windows.Forms.Button();
            this.Tb_Value = new System.Windows.Forms.TextBox();
            this.Cb_Type = new System.Windows.Forms.ComboBox();
            this.P_Content = new System.Windows.Forms.Panel();
            this.label27 = new System.Windows.Forms.Label();
            this.Gb_Config.SuspendLayout();
            this.Gb_Data.SuspendLayout();
            this.Gb_Write.SuspendLayout();
            this.P_Content.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gb_Config
            // 
            this.Gb_Config.Controls.Add(this.Btn_DisConnect);
            this.Gb_Config.Controls.Add(this.Btn_Connect);
            this.Gb_Config.Controls.Add(this.Tb_Port);
            this.Gb_Config.Controls.Add(this.label2);
            this.Gb_Config.Controls.Add(this.Tb_IP);
            this.Gb_Config.Controls.Add(this.label1);
            this.Gb_Config.Location = new System.Drawing.Point(14, 12);
            this.Gb_Config.Name = "Gb_Config";
            this.Gb_Config.Size = new System.Drawing.Size(489, 57);
            this.Gb_Config.TabIndex = 0;
            this.Gb_Config.TabStop = false;
            this.Gb_Config.Text = "通信配置";
            // 
            // Btn_DisConnect
            // 
            this.Btn_DisConnect.Location = new System.Drawing.Point(402, 21);
            this.Btn_DisConnect.Name = "Btn_DisConnect";
            this.Btn_DisConnect.Size = new System.Drawing.Size(75, 23);
            this.Btn_DisConnect.TabIndex = 5;
            this.Btn_DisConnect.Text = "断开连接";
            this.Btn_DisConnect.UseVisualStyleBackColor = true;
            this.Btn_DisConnect.Click += new System.EventHandler(this.Btn_DisConnect_Click);
            // 
            // Btn_Connect
            // 
            this.Btn_Connect.Location = new System.Drawing.Point(320, 21);
            this.Btn_Connect.Name = "Btn_Connect";
            this.Btn_Connect.Size = new System.Drawing.Size(75, 23);
            this.Btn_Connect.TabIndex = 4;
            this.Btn_Connect.Text = "建立连接";
            this.Btn_Connect.UseVisualStyleBackColor = true;
            this.Btn_Connect.Click += new System.EventHandler(this.Btn_Connect_Click);
            // 
            // Tb_Port
            // 
            this.Tb_Port.Location = new System.Drawing.Point(245, 22);
            this.Tb_Port.Name = "Tb_Port";
            this.Tb_Port.Size = new System.Drawing.Size(67, 21);
            this.Tb_Port.TabIndex = 3;
            this.Tb_Port.Text = "2000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(188, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "端口号：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Tb_IP
            // 
            this.Tb_IP.Location = new System.Drawing.Point(72, 22);
            this.Tb_IP.Name = "Tb_IP";
            this.Tb_IP.Size = new System.Drawing.Size(112, 21);
            this.Tb_IP.TabIndex = 1;
            this.Tb_IP.Text = "192.168.137.9";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP地址：";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Gb_Data
            // 
            this.Gb_Data.Controls.Add(this.label26);
            this.Gb_Data.Controls.Add(this.label25);
            this.Gb_Data.Controls.Add(this.label24);
            this.Gb_Data.Controls.Add(this.textBox32);
            this.Gb_Data.Controls.Add(this.textBox29);
            this.Gb_Data.Controls.Add(this.textBox26);
            this.Gb_Data.Controls.Add(this.textBox23);
            this.Gb_Data.Controls.Add(this.textBox20);
            this.Gb_Data.Controls.Add(this.textBox17);
            this.Gb_Data.Controls.Add(this.textBox14);
            this.Gb_Data.Controls.Add(this.textBox11);
            this.Gb_Data.Controls.Add(this.textBox8);
            this.Gb_Data.Controls.Add(this.textBox5);
            this.Gb_Data.Controls.Add(this.label13);
            this.Gb_Data.Controls.Add(this.textBox31);
            this.Gb_Data.Controls.Add(this.textBox30);
            this.Gb_Data.Controls.Add(this.label14);
            this.Gb_Data.Controls.Add(this.label11);
            this.Gb_Data.Controls.Add(this.textBox28);
            this.Gb_Data.Controls.Add(this.label15);
            this.Gb_Data.Controls.Add(this.label18);
            this.Gb_Data.Controls.Add(this.textBox27);
            this.Gb_Data.Controls.Add(this.label16);
            this.Gb_Data.Controls.Add(this.label12);
            this.Gb_Data.Controls.Add(this.label22);
            this.Gb_Data.Controls.Add(this.textBox25);
            this.Gb_Data.Controls.Add(this.label17);
            this.Gb_Data.Controls.Add(this.textBox24);
            this.Gb_Data.Controls.Add(this.label21);
            this.Gb_Data.Controls.Add(this.label7);
            this.Gb_Data.Controls.Add(this.label20);
            this.Gb_Data.Controls.Add(this.textBox22);
            this.Gb_Data.Controls.Add(this.label19);
            this.Gb_Data.Controls.Add(this.textBox21);
            this.Gb_Data.Controls.Add(this.label8);
            this.Gb_Data.Controls.Add(this.textBox19);
            this.Gb_Data.Controls.Add(this.textBox18);
            this.Gb_Data.Controls.Add(this.label9);
            this.Gb_Data.Controls.Add(this.textBox16);
            this.Gb_Data.Controls.Add(this.textBox15);
            this.Gb_Data.Controls.Add(this.label10);
            this.Gb_Data.Controls.Add(this.textBox13);
            this.Gb_Data.Controls.Add(this.textBox12);
            this.Gb_Data.Controls.Add(this.label5);
            this.Gb_Data.Controls.Add(this.textBox10);
            this.Gb_Data.Controls.Add(this.textBox9);
            this.Gb_Data.Controls.Add(this.label6);
            this.Gb_Data.Controls.Add(this.textBox7);
            this.Gb_Data.Controls.Add(this.textBox6);
            this.Gb_Data.Controls.Add(this.label4);
            this.Gb_Data.Controls.Add(this.textBox4);
            this.Gb_Data.Controls.Add(this.textBox3);
            this.Gb_Data.Controls.Add(this.label3);
            this.Gb_Data.Location = new System.Drawing.Point(14, 76);
            this.Gb_Data.Name = "Gb_Data";
            this.Gb_Data.Size = new System.Drawing.Size(489, 317);
            this.Gb_Data.TabIndex = 1;
            this.Gb_Data.TabStop = false;
            this.Gb_Data.Text = "读取数据";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.ForeColor = System.Drawing.Color.MediumBlue;
            this.label26.Location = new System.Drawing.Point(339, 17);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(47, 12);
            this.label26.TabIndex = 132;
            this.label26.Text = "第 3 个";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.ForeColor = System.Drawing.Color.MediumBlue;
            this.label25.Location = new System.Drawing.Point(261, 17);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(47, 12);
            this.label25.TabIndex = 131;
            this.label25.Text = "第 2 个";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.ForeColor = System.Drawing.Color.MediumBlue;
            this.label24.Location = new System.Drawing.Point(181, 17);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(47, 12);
            this.label24.TabIndex = 130;
            this.label24.Text = "第 1 个";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox32
            // 
            this.textBox32.Location = new System.Drawing.Point(327, 279);
            this.textBox32.Name = "textBox32";
            this.textBox32.ReadOnly = true;
            this.textBox32.Size = new System.Drawing.Size(73, 21);
            this.textBox32.TabIndex = 129;
            this.textBox32.Tag = "9:3:116.0";
            this.textBox32.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox32.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox29
            // 
            this.textBox29.Location = new System.Drawing.Point(327, 252);
            this.textBox29.Name = "textBox29";
            this.textBox29.ReadOnly = true;
            this.textBox29.Size = new System.Drawing.Size(73, 21);
            this.textBox29.TabIndex = 126;
            this.textBox29.Tag = "8:3:96.0";
            this.textBox29.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox29.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox26
            // 
            this.textBox26.Location = new System.Drawing.Point(327, 225);
            this.textBox26.Name = "textBox26";
            this.textBox26.ReadOnly = true;
            this.textBox26.Size = new System.Drawing.Size(73, 21);
            this.textBox26.TabIndex = 123;
            this.textBox26.Tag = "7:3:80.0";
            this.textBox26.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox26.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox23
            // 
            this.textBox23.Location = new System.Drawing.Point(327, 198);
            this.textBox23.Name = "textBox23";
            this.textBox23.ReadOnly = true;
            this.textBox23.Size = new System.Drawing.Size(73, 21);
            this.textBox23.TabIndex = 120;
            this.textBox23.Tag = "6:3:56.0";
            this.textBox23.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox23.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox20
            // 
            this.textBox20.Location = new System.Drawing.Point(327, 171);
            this.textBox20.Name = "textBox20";
            this.textBox20.ReadOnly = true;
            this.textBox20.Size = new System.Drawing.Size(73, 21);
            this.textBox20.TabIndex = 117;
            this.textBox20.Tag = "5:3:36.0";
            this.textBox20.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox20.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox17
            // 
            this.textBox17.Location = new System.Drawing.Point(327, 144);
            this.textBox17.Name = "textBox17";
            this.textBox17.ReadOnly = true;
            this.textBox17.Size = new System.Drawing.Size(73, 21);
            this.textBox17.TabIndex = 114;
            this.textBox17.Tag = "4:3:24.0";
            this.textBox17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox17.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox14
            // 
            this.textBox14.Location = new System.Drawing.Point(327, 117);
            this.textBox14.Name = "textBox14";
            this.textBox14.ReadOnly = true;
            this.textBox14.Size = new System.Drawing.Size(73, 21);
            this.textBox14.TabIndex = 111;
            this.textBox14.Tag = "3:3:14.0";
            this.textBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox14.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox11
            // 
            this.textBox11.Location = new System.Drawing.Point(327, 90);
            this.textBox11.Name = "textBox11";
            this.textBox11.ReadOnly = true;
            this.textBox11.Size = new System.Drawing.Size(73, 21);
            this.textBox11.TabIndex = 108;
            this.textBox11.Tag = "2:3:8.0";
            this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox11.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(327, 63);
            this.textBox8.Name = "textBox8";
            this.textBox8.ReadOnly = true;
            this.textBox8.Size = new System.Drawing.Size(73, 21);
            this.textBox8.TabIndex = 105;
            this.textBox8.Tag = "1:3:3.0";
            this.textBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox8.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(327, 36);
            this.textBox5.Name = "textBox5";
            this.textBox5.ReadOnly = true;
            this.textBox5.Size = new System.Drawing.Size(73, 21);
            this.textBox5.TabIndex = 102;
            this.textBox5.Tag = "0:3:0.2";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox5.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.MediumBlue;
            this.label13.Location = new System.Drawing.Point(412, 284);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(35, 12);
            this.label13.TabIndex = 43;
            this.label13.Text = "lreal";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox31
            // 
            this.textBox31.Location = new System.Drawing.Point(248, 279);
            this.textBox31.Name = "textBox31";
            this.textBox31.ReadOnly = true;
            this.textBox31.Size = new System.Drawing.Size(73, 21);
            this.textBox31.TabIndex = 128;
            this.textBox31.Tag = "9:2:108.0";
            this.textBox31.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox31.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox30
            // 
            this.textBox30.Location = new System.Drawing.Point(169, 279);
            this.textBox30.Name = "textBox30";
            this.textBox30.ReadOnly = true;
            this.textBox30.Size = new System.Drawing.Size(73, 21);
            this.textBox30.TabIndex = 127;
            this.textBox30.Tag = "9:1:100.0";
            this.textBox30.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox30.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.MediumBlue;
            this.label14.Location = new System.Drawing.Point(412, 257);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(29, 12);
            this.label14.TabIndex = 42;
            this.label14.Text = "real";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(28, 283);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 12);
            this.label11.TabIndex = 31;
            this.label11.Text = "双精度浮点型(double)：";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox28
            // 
            this.textBox28.Location = new System.Drawing.Point(248, 252);
            this.textBox28.Name = "textBox28";
            this.textBox28.ReadOnly = true;
            this.textBox28.Size = new System.Drawing.Size(73, 21);
            this.textBox28.TabIndex = 125;
            this.textBox28.Tag = "8:2:92.0";
            this.textBox28.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox28.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.MediumBlue;
            this.label15.Location = new System.Drawing.Point(412, 230);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(35, 12);
            this.label15.TabIndex = 41;
            this.label15.Text = "lword";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.Color.MediumBlue;
            this.label18.Location = new System.Drawing.Point(412, 149);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(29, 12);
            this.label18.TabIndex = 38;
            this.label18.Text = "dint";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox27
            // 
            this.textBox27.Location = new System.Drawing.Point(169, 252);
            this.textBox27.Name = "textBox27";
            this.textBox27.ReadOnly = true;
            this.textBox27.Size = new System.Drawing.Size(73, 21);
            this.textBox27.TabIndex = 124;
            this.textBox27.Tag = "8:1:88.0";
            this.textBox27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox27.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.MediumBlue;
            this.label16.Location = new System.Drawing.Point(412, 203);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(29, 12);
            this.label16.TabIndex = 40;
            this.label16.Text = "lint";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(34, 256);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 12);
            this.label12.TabIndex = 28;
            this.label12.Text = "单精度浮点型(float)：";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.ForeColor = System.Drawing.Color.MediumBlue;
            this.label22.Location = new System.Drawing.Point(412, 41);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(29, 12);
            this.label22.TabIndex = 34;
            this.label22.Text = "bool";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox25
            // 
            this.textBox25.Location = new System.Drawing.Point(248, 225);
            this.textBox25.Name = "textBox25";
            this.textBox25.ReadOnly = true;
            this.textBox25.Size = new System.Drawing.Size(73, 21);
            this.textBox25.TabIndex = 122;
            this.textBox25.Tag = "7:2:72.0";
            this.textBox25.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox25.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.ForeColor = System.Drawing.Color.MediumBlue;
            this.label17.Location = new System.Drawing.Point(412, 176);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(35, 12);
            this.label17.TabIndex = 39;
            this.label17.Text = "dword";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox24
            // 
            this.textBox24.Location = new System.Drawing.Point(169, 225);
            this.textBox24.Name = "textBox24";
            this.textBox24.ReadOnly = true;
            this.textBox24.Size = new System.Drawing.Size(73, 21);
            this.textBox24.TabIndex = 121;
            this.textBox24.Tag = "7:1:64.0";
            this.textBox24.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox24.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.ForeColor = System.Drawing.Color.MediumBlue;
            this.label21.Location = new System.Drawing.Point(412, 68);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(29, 12);
            this.label21.TabIndex = 35;
            this.label21.Text = "byte";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(34, 229);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 12);
            this.label7.TabIndex = 25;
            this.label7.Text = "无符号长整型(ulong)：";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.Color.MediumBlue;
            this.label20.Location = new System.Drawing.Point(412, 95);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(23, 12);
            this.label20.TabIndex = 36;
            this.label20.Text = "int";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox22
            // 
            this.textBox22.Location = new System.Drawing.Point(248, 198);
            this.textBox22.Name = "textBox22";
            this.textBox22.ReadOnly = true;
            this.textBox22.Size = new System.Drawing.Size(73, 21);
            this.textBox22.TabIndex = 119;
            this.textBox22.Tag = "6:2:48.0";
            this.textBox22.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox22.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.Color.MediumBlue;
            this.label19.Location = new System.Drawing.Point(412, 122);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(29, 12);
            this.label19.TabIndex = 37;
            this.label19.Text = "word";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox21
            // 
            this.textBox21.Location = new System.Drawing.Point(169, 198);
            this.textBox21.Name = "textBox21";
            this.textBox21.ReadOnly = true;
            this.textBox21.Size = new System.Drawing.Size(73, 21);
            this.textBox21.TabIndex = 118;
            this.textBox21.Tag = "6:1:40.0";
            this.textBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox21.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(40, 202);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 12);
            this.label8.TabIndex = 22;
            this.label8.Text = "有符号长整型(long)：";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox19
            // 
            this.textBox19.Location = new System.Drawing.Point(248, 171);
            this.textBox19.Name = "textBox19";
            this.textBox19.ReadOnly = true;
            this.textBox19.Size = new System.Drawing.Size(73, 21);
            this.textBox19.TabIndex = 116;
            this.textBox19.Tag = "5:2:32.0";
            this.textBox19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox19.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox18
            // 
            this.textBox18.Location = new System.Drawing.Point(169, 171);
            this.textBox18.Name = "textBox18";
            this.textBox18.ReadOnly = true;
            this.textBox18.Size = new System.Drawing.Size(73, 21);
            this.textBox18.TabIndex = 115;
            this.textBox18.Tag = "5:1:28.0";
            this.textBox18.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox18.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(52, 175);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 12);
            this.label9.TabIndex = 19;
            this.label9.Text = "无符号整型(uint)：";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(248, 144);
            this.textBox16.Name = "textBox16";
            this.textBox16.ReadOnly = true;
            this.textBox16.Size = new System.Drawing.Size(73, 21);
            this.textBox16.TabIndex = 113;
            this.textBox16.Tag = "4:2:20.0";
            this.textBox16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox16.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox15
            // 
            this.textBox15.Location = new System.Drawing.Point(169, 144);
            this.textBox15.Name = "textBox15";
            this.textBox15.ReadOnly = true;
            this.textBox15.Size = new System.Drawing.Size(73, 21);
            this.textBox15.TabIndex = 112;
            this.textBox15.Tag = "4:1:16.0";
            this.textBox15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox15.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(58, 148);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(107, 12);
            this.label10.TabIndex = 16;
            this.label10.Text = "有符号整型(int)：";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(248, 117);
            this.textBox13.Name = "textBox13";
            this.textBox13.ReadOnly = true;
            this.textBox13.Size = new System.Drawing.Size(73, 21);
            this.textBox13.TabIndex = 110;
            this.textBox13.Tag = "3:2:12.0";
            this.textBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox13.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox12
            // 
            this.textBox12.Location = new System.Drawing.Point(169, 117);
            this.textBox12.Name = "textBox12";
            this.textBox12.ReadOnly = true;
            this.textBox12.Size = new System.Drawing.Size(73, 21);
            this.textBox12.TabIndex = 109;
            this.textBox12.Tag = "3:1:10.0";
            this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox12.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 12);
            this.label5.TabIndex = 13;
            this.label5.Text = "无符号短整型(ushort)：";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(248, 90);
            this.textBox10.Name = "textBox10";
            this.textBox10.ReadOnly = true;
            this.textBox10.Size = new System.Drawing.Size(73, 21);
            this.textBox10.TabIndex = 107;
            this.textBox10.Tag = "2:2:6.0";
            this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox10.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(169, 90);
            this.textBox9.Name = "textBox9";
            this.textBox9.ReadOnly = true;
            this.textBox9.Size = new System.Drawing.Size(73, 21);
            this.textBox9.TabIndex = 106;
            this.textBox9.Tag = "2:1:4.0";
            this.textBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox9.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(34, 94);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 12);
            this.label6.TabIndex = 10;
            this.label6.Text = "有符号短整型(short)：";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(248, 63);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(73, 21);
            this.textBox7.TabIndex = 104;
            this.textBox7.Tag = "1:2:2.0";
            this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox7.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(169, 63);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(73, 21);
            this.textBox6.TabIndex = 103;
            this.textBox6.Tag = "1:1:1.0";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox6.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(52, 67);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 12);
            this.label4.TabIndex = 7;
            this.label4.Text = "无符号字节(byte)：";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(248, 36);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(73, 21);
            this.textBox4.TabIndex = 101;
            this.textBox4.Tag = "0:2:0.1";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox4.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(169, 36);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(73, 21);
            this.textBox3.TabIndex = 100;
            this.textBox3.Tag = "0:1:0.0";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox3.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(76, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "布尔型(bool)：";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Gb_Write
            // 
            this.Gb_Write.Controls.Add(this.Lb_Message);
            this.Gb_Write.Controls.Add(this.label23);
            this.Gb_Write.Controls.Add(this.Btn_Write);
            this.Gb_Write.Controls.Add(this.Tb_Value);
            this.Gb_Write.Controls.Add(this.Cb_Type);
            this.Gb_Write.Location = new System.Drawing.Point(14, 399);
            this.Gb_Write.Name = "Gb_Write";
            this.Gb_Write.Size = new System.Drawing.Size(489, 53);
            this.Gb_Write.TabIndex = 2;
            this.Gb_Write.TabStop = false;
            this.Gb_Write.Text = "写入数据";
            // 
            // Lb_Message
            // 
            this.Lb_Message.AutoSize = true;
            this.Lb_Message.ForeColor = System.Drawing.Color.MediumBlue;
            this.Lb_Message.Location = new System.Drawing.Point(286, 25);
            this.Lb_Message.Name = "Lb_Message";
            this.Lb_Message.Size = new System.Drawing.Size(0, 12);
            this.Lb_Message.TabIndex = 45;
            this.Lb_Message.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.Color.MediumBlue;
            this.label23.Location = new System.Drawing.Point(224, 25);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(65, 12);
            this.label23.TabIndex = 44;
            this.label23.Text = "选择写入：";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btn_Write
            // 
            this.Btn_Write.Location = new System.Drawing.Point(151, 20);
            this.Btn_Write.Name = "Btn_Write";
            this.Btn_Write.Size = new System.Drawing.Size(65, 23);
            this.Btn_Write.TabIndex = 6;
            this.Btn_Write.Text = "写入PLC";
            this.Btn_Write.UseVisualStyleBackColor = true;
            this.Btn_Write.Click += new System.EventHandler(this.Btn_Write_Click);
            // 
            // Tb_Value
            // 
            this.Tb_Value.Location = new System.Drawing.Point(72, 21);
            this.Tb_Value.Name = "Tb_Value";
            this.Tb_Value.Size = new System.Drawing.Size(73, 21);
            this.Tb_Value.TabIndex = 1;
            // 
            // Cb_Type
            // 
            this.Cb_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Type.FormattingEnabled = true;
            this.Cb_Type.Items.AddRange(new object[] {
            "Bool",
            "Byte",
            "Short",
            "UShort",
            "Int",
            "UInt",
            "Long",
            "ULong",
            "Float",
            "Double"});
            this.Cb_Type.Location = new System.Drawing.Point(6, 21);
            this.Cb_Type.Name = "Cb_Type";
            this.Cb_Type.Size = new System.Drawing.Size(62, 20);
            this.Cb_Type.TabIndex = 0;
            // 
            // P_Content
            // 
            this.P_Content.Controls.Add(this.label27);
            this.P_Content.Controls.Add(this.Gb_Write);
            this.P_Content.Controls.Add(this.Gb_Config);
            this.P_Content.Controls.Add(this.Gb_Data);
            this.P_Content.Location = new System.Drawing.Point(12, 12);
            this.P_Content.Name = "P_Content";
            this.P_Content.Size = new System.Drawing.Size(525, 479);
            this.P_Content.TabIndex = 3;
            this.P_Content.Visible = false;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(140, 458);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(263, 12);
            this.label27.TabIndex = 3;
            this.label27.Text = "选择 读取数据 区域的文本框，再进行 写入数据";
            // 
            // OUCForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(620, 571);
            this.Controls.Add(this.P_Content);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "OUCForm";
            this.ShowIcon = false;
            this.Text = "开放式用户通信";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OUCForm_FormClosing);
            this.Load += new System.EventHandler(this.OUCForm_Load);
            this.Shown += new System.EventHandler(this.OUCForm_Shown);
            this.Gb_Config.ResumeLayout(false);
            this.Gb_Config.PerformLayout();
            this.Gb_Data.ResumeLayout(false);
            this.Gb_Data.PerformLayout();
            this.Gb_Write.ResumeLayout(false);
            this.Gb_Write.PerformLayout();
            this.P_Content.ResumeLayout(false);
            this.P_Content.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Gb_Config;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Tb_IP;
        private System.Windows.Forms.TextBox Tb_Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Btn_DisConnect;
        private System.Windows.Forms.Button Btn_Connect;
        private System.Windows.Forms.GroupBox Gb_Data;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox25;
        private System.Windows.Forms.TextBox textBox24;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox22;
        private System.Windows.Forms.TextBox textBox21;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox19;
        private System.Windows.Forms.TextBox textBox18;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox16;
        private System.Windows.Forms.TextBox textBox15;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox13;
        private System.Windows.Forms.TextBox textBox12;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox31;
        private System.Windows.Forms.TextBox textBox30;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBox28;
        private System.Windows.Forms.TextBox textBox27;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox textBox32;
        private System.Windows.Forms.TextBox textBox29;
        private System.Windows.Forms.TextBox textBox26;
        private System.Windows.Forms.TextBox textBox23;
        private System.Windows.Forms.TextBox textBox20;
        private System.Windows.Forms.TextBox textBox17;
        private System.Windows.Forms.TextBox textBox14;
        private System.Windows.Forms.TextBox textBox11;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.GroupBox Gb_Write;
        private System.Windows.Forms.ComboBox Cb_Type;
        private System.Windows.Forms.TextBox Tb_Value;
        private System.Windows.Forms.Button Btn_Write;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label Lb_Message;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Panel P_Content;
        private System.Windows.Forms.Label label27;
    }
}