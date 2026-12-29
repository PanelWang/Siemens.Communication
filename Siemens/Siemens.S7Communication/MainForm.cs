using Siemens.S7Core;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Siemens.S7Communication
{
    public partial class MainForm : Form
    {
        private S7Client client = null;
        private TextBoxModel[] tbms = null;
        private TextBoxModel selectWrite = null;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Cb_Type.SelectedIndex = 0;
            EnableButton(false);
            LoadTextBoxCollection();
            BindCombox();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (client != null)
            {
                client.Disconnect();
            }
        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            EnableButton(true);
            try
            {
                string ip = Tb_IP.Text.Trim();
                if (string.IsNullOrEmpty(ip))
                {
                    MessageBox.Show("请输入正确的IP地址");
                    Btn_Connect.Enabled = true;
                    return;
                }

                var cupType = (CpuType)Enum.Parse(typeof(CpuType), Cb_Cpu.SelectedItem.ToString());

                client = new S7Client(cupType, ip, 0, 0);
                client.Connect();
                EnableButton(true);

                SetTextBoxValue(client.ReadClass<CommunicationData>(100, 0));
            }
            catch (System.Exception ex)
            {
                EnableButton(false);
                MessageBox.Show($"连接失败：{ex.Message}");
                throw ex;
            }
        }

        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            if (client != null)
            {
                client.Disconnect();
                EnableButton(false);
                foreach (TextBoxModel item in tbms) item.TextBox.Text = "";
            }
        }

        private void Btn_ReadM_Click(object sender, EventArgs e)
        {
            var mw = client.ReadSingle("MW0");
            MessageBox.Show($"MW0: {mw}");
        }

        private void Btn_Write_Click(object sender, EventArgs e)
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
                    case DataType.Bool:  //.DBX	位访问（bit）Bool，1 位
                        client.WriteSingle($"DB100.DBX{selectWrite.ByteOffset}.{selectWrite.BitOffset}", bool.Parse(value));
                        break;
                    case DataType.Byte:  //.DBB	字节访问（8bit）Byte / USInt，8 位
                        client.WriteSingle($"DB100.DBB{selectWrite.ByteOffset}.0", byte.Parse(value));
                        break;
                    case DataType.Short: //.DBW	字访问（16bit）Word / Int / UInt，16 位
                        client.WriteSingle($"DB100.DBW{selectWrite.ByteOffset}.0", short.Parse(value));
                        break;
                    case DataType.UShort: //.DBW 字访问（16bit）Word / Int / UInt，16 位
                        client.WriteSingle($"DB100.DBW{selectWrite.ByteOffset}.0", ushort.Parse(value));
                        break;
                    case DataType.Int:   //.DBD	双字访问（32bit）DWord / DInt / Real，32 位	
                        client.WriteSingle($"DB100.DBD{selectWrite.ByteOffset}.0", int.Parse(value));
                        break;
                    case DataType.UInt:   //.DBD 双字访问（32bit）DWord / DInt / Real，32 位	
                        client.WriteSingle($"DB100.DBD{selectWrite.ByteOffset}.0", uint.Parse(value));
                        break;
                    case DataType.Float:  //.DBD 双字访问（32bit）DWord / DInt / Real，32 位	
                        client.WriteSingle($"DB100.DBD{selectWrite.ByteOffset}.0", float.Parse(value));
                        break;
                    case DataType.Double:  //.DBB 8字节（64bit）	LInt/LReal
                        client.WriteSingle($"DB100.DBB{selectWrite.ByteOffset}.0", double.Parse(value));
                        break;
                }

                //重新获取数据
                SetTextBoxValue(client.ReadClass<CommunicationData>(100, 0));

                MessageBox.Show("写入成功");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("写入PLC数据异常，" + ex.Message);
            }
        }

        private void TextBox_Click(object sender, EventArgs e)
        {
            var tb = sender as TextBox;
            int[] parts = tb.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
            DataType type = (DataType)parts[0];
            selectWrite = tbms.Where(p => p.DataType == type && p.Index == parts[1]).Single();
            Lb_Message.Text = $"类型为【{type}】的第 {parts[1]} 个 文本框";
            Cb_Type.SelectedIndex = parts[0];
        }

        private void SetTextBoxValue(CommunicationData data)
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

        private void BindCombox()
        {
            var arrs = Enum.GetNames(typeof(CpuType));
            Cb_Cpu.Items.AddRange(arrs);
            Cb_Cpu.SelectedIndex = arrs.Length - 1;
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
    }
}
