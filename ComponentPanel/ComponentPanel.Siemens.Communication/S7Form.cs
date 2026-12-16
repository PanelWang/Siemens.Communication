using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.Siemens.Communication
{
    public partial class S7Form : Form
    {
        private S7NetLib s7NetLib = null;
        private TextBoxModel[] tbms = null;
        private TextBoxModel selectWrite = null;

        public S7Form()
        {
            InitializeComponent();

            //避免在窗体加载时出现闪烁
            this.SuspendLayout();
            P_Content.Visible = false;
        }

        private void S7Form_Load(object sender, System.EventArgs e)
        {
            Cb_Type.SelectedIndex = 0;
            EnableButton(false);
            LoadTextBoxCollection();
            BindCombox();
        }

        private void S7Form_Shown(object sender, System.EventArgs e)
        {
            P_Content.Visible = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// telnet 192.168.137.9 102  是否是通的，102是 PLC的默认端口号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Connect_Click(object sender, System.EventArgs e)
        {
            Btn_Connect.Enabled = false;
            try
            {
                string ip = Tb_IP.Text.Trim();
                int cupType = Convert.ToInt32(Cb_Cpu.SelectedValue);
                if (string.IsNullOrEmpty(ip) || cupType == 0)
                {
                    MessageBox.Show("请输入正确的IP地址和类型。");
                    Btn_Connect.Enabled = true;
                    return;
                }

                s7NetLib = new S7NetLib((S7.Net.CpuType)cupType, ip, 0, 0);
                s7NetLib.Connect();
                EnableButton(true);

                //批量读取字节
                byte[] bytes = s7NetLib.ReadBytes(S7.Net.DataType.DataBlock, 200, 0, 76); //读取DB200的前76个字节
                UpdateTextBox(bytes);
                //批量读取类对象，long 和 ulong 类型数据测试读不到
                //PlcData data = s7NetLib.ReadClass<PlcData>(200, 0);   //DB200开始读取，偏移量为0
                //SetTextBoxValue(data);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"连接失败：{ex.Message}");  
                throw ex;
            }
        }

        private void Btn_DisConnect_Click(object sender, System.EventArgs e)
        {
            if (s7NetLib != null)
            {
                s7NetLib.Disconnect();
                EnableButton(false);
                foreach (TextBoxModel item in tbms) item.TextBox.Text = "";
            }
        }

        private void Btn_Write_Click(object sender, System.EventArgs e)
        {
            string value = Tb_Value.Text.Trim();
            if (string.IsNullOrEmpty(value))
            {
                MessageBox.Show("请输入要写入的值。");
                return;
            }

            try
            {
                switch (selectWrite.DataType)
                {
                    case DataType.Bool:  //.DBX	1位（bit）	Bool布尔型
                        s7NetLib.WriteSingle($"DB200.DBX{selectWrite.ByteOffset}.{selectWrite.BitOffset}", bool.Parse(value));
                        break;
                    case DataType.Byte:  //.DBB	1字节（8bit）	Byte/SInt
                        s7NetLib.WriteSingle($"DB200.DBB{selectWrite.ByteOffset}.0", byte.Parse(value));
                        break;
                    case DataType.Short: //.DBW	2字节（16bit）	Int/UShort/Word
                        s7NetLib.WriteSingle($"DB200.DBW{selectWrite.ByteOffset}.0", short.Parse(value));
                        break;
                    case DataType.UShort: //.DBW	2字节（16bit）	Int/UShort/Word
                        s7NetLib.WriteSingle($"DB200.DBW{selectWrite.ByteOffset}.0", ushort.Parse(value));
                        break;
                    case DataType.Int:   //.DBD	4字节（32bit）	DInt/UInt/Real
                        s7NetLib.WriteSingle($"DB200.DBD{selectWrite.ByteOffset}.0", int.Parse(value));
                        break;
                    case DataType.UInt:   //.DBD	4字节（32bit）	DInt/UInt/Real
                        s7NetLib.WriteSingle($"DB200.DBD{selectWrite.ByteOffset}.0", uint.Parse(value));
                        break;
                    case DataType.Long:  //.DBX	8字节（64bit）	LInt/LReal
                        s7NetLib.WriteSingle($"DB200.DBX{selectWrite.ByteOffset}.0", long.Parse(value));
                        break;
                    case DataType.ULong:   //.DBX	8字节（64bit）	LInt/LReal
                        s7NetLib.WriteSingle($"DB200.DBX{selectWrite.ByteOffset}.0", ulong.Parse(value));
                        break;
                    case DataType.Float:  //.DBD	4字节（32bit）	DInt/UInt/Real
                        s7NetLib.WriteSingle($"DB200.DBD{selectWrite.ByteOffset}.0", float.Parse(value));
                        break;
                    case DataType.Double:  //.DBX	8字节（64bit）	LInt/LReal
                        s7NetLib.WriteSingle($"DB200.DBX{selectWrite.ByteOffset}.0", double.Parse(value));
                        break;
                }

                //重新获取数据
                byte[] bytes = s7NetLib.ReadBytes(S7.Net.DataType.DataBlock, 200, 0, 76); //读取DB200的前76个字节
                UpdateTextBox(bytes);

                MessageBox.Show("写入成功");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("写入PLC数据异常，" + ex.Message);
            }
        }

        private void Btn_ReadM_Click(object sender, EventArgs e)
        {
            var mw = s7NetLib.ReadSingle("MW0");
            MessageBox.Show($"MW0: {mw}");
        }

        private void UpdateTextBox(byte[] bytes)
        {
            this.SafeInvoke(() =>
            {
                foreach (TextBoxModel item in tbms)
                {
                    switch (item.DataType)
                    {
                        case DataType.Bool:
                            item.TextBox.Text = DataConvert.GetBoolFromByteArray(bytes, item.ByteOffset, item.BitOffset).ToString();
                            break;
                        case DataType.Byte:
                            item.TextBox.Text = DataConvert.GetByteFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.Short:
                            item.TextBox.Text = DataConvert.GetShortFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.UShort:
                            item.TextBox.Text = DataConvert.GetUShortFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.Int:
                            item.TextBox.Text = DataConvert.GetIntFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.UInt:
                            item.TextBox.Text = DataConvert.GetUIntFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.Long:
                            item.TextBox.Text = DataConvert.GetLongFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.ULong:
                            item.TextBox.Text = DataConvert.GetULongFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.Float:
                            item.TextBox.Text = DataConvert.GetFloatFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                        case DataType.Double:
                            item.TextBox.Text = DataConvert.GetDoubleFromByteArray(bytes, item.ByteOffset).ToString();
                            break;
                    }
                }
            });
        }

        private void SetTextBoxValue(PlcData data)
        {
            if (data != null)
            {
                textBox3.Text = data.Bool_1.ToString();
                textBox4.Text = data.Bool_2.ToString();
                textBox5.Text = data.Bool_3.ToString();

                textBox6.Text = data.Byte_1.ToString();
                textBox7.Text = data.Byte_2.ToString();
                textBox8.Text = data.Byte_3.ToString();

                textBox9.Text = data.Short_1.ToString();
                textBox10.Text = data.Short_2.ToString();
                textBox11.Text = data.Short_3.ToString();

                textBox12.Text = data.UShort_1.ToString();
                textBox13.Text = data.UShort_2.ToString();
                textBox14.Text = data.UShort_3.ToString();

                textBox15.Text = data.Int_1.ToString();
                textBox16.Text = data.Int_2.ToString();
                textBox17.Text = data.Int_3.ToString();

                textBox18.Text = data.UInt_1.ToString();
                textBox19.Text = data.UInt_2.ToString();
                textBox20.Text = data.UInt_3.ToString();

                textBox27.Text = data.Float_1.ToString();
                textBox28.Text = data.Float_2.ToString();
                textBox29.Text = data.Float_3.ToString();

                textBox30.Text = data.Double_1.ToString();
                textBox31.Text = data.Double_2.ToString();
                textBox32.Text = data.Double_3.ToString();
            }
            else
            {
                MessageBox.Show("获取数据为空");
            }
        }

        private void TextBox_Click(object sender, System.EventArgs e)
        {
            var tb = sender as TextBox;
            int[] parts = tb.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
            DataType type = (DataType)parts[0];
            selectWrite = tbms.Where(p => p.DataType == type && p.Index == parts[1]).Single();
            Lb_Message.Text = $"类型为【{type}】的第 {parts[1]} 个 文本框";
            Cb_Type.SelectedIndex = parts[0];
        }

        private void BindCombox()
        {
            Dictionary<int, string> cpuTypes = new Dictionary<int, string>
            {
                { 0, "S7-200" },
                { 2, "S7-200 Smart" },
                { 10, "S7-300" },
                { 20, "S7-400" },
                { 30, "S7-1200" },
                { 40, "S7-1500" }
            };

            Cb_Cpu.ValueMember = "Key";
            Cb_Cpu.DisplayMember = "Value";
            Cb_Cpu.DataSource = new BindingSource(cpuTypes, null);
            Cb_Cpu.SelectedValue = 40;
        }

        private void LoadTextBoxCollection()
        {
            tbms = Gb_Data.Controls.OfType<TextBox>().OrderBy(tb => tb.TabIndex).Select(tb => new TextBoxModel { TextBox = tb }).ToArray();
            foreach (TextBoxModel item in tbms)
            {
                int[] parts = item.TextBox.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
                if (parts.Length == 4)
                {
                    item.DataType = (DataType)parts[0];
                    item.Index = parts[1];
                    item.ByteOffset = parts[2];
                    item.BitOffset = parts[3];
                }
                item.TextBox.Text = "";
            }
            selectWrite = tbms[0];
            Lb_Message.Text = $"类型为【{selectWrite.DataType}】的第 {selectWrite.Index} 个 文本框";
        }

        private void EnableButton(bool isConnect)
        {
            this.SafeInvoke(() =>
            {
                Btn_Connect.Enabled = !isConnect;
                Btn_DisConnect.Enabled = isConnect;
                Btn_Write.Enabled = isConnect;
                Btn_ReadM.Enabled = isConnect;
            });
        }

        private void S7Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (s7NetLib != null)
            {
                s7NetLib.Disconnect();
            }
        }

        
    }
}
