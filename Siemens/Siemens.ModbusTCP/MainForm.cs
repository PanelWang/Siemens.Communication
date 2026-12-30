using System;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Windows.Forms;

namespace Siemens.ModbusTCP
{
    public partial class MainForm : Form
    {
        private ModbusEthernetMaster _master;
        private TextBoxModel[] tbms = null;
        private TextBoxModel selectWrite = null;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Cb_Type.SelectedIndex = 0;
            SetButtonState(false);
            LoadTextBoxCollection();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_master != null)
            {
                _master.Disconnect();
                _master = null;
            }
        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            SetButtonState(true);

            string ipAddress = Tb_IPAddress.GetText();
            int port = Tb_Port.GetTextToInt();

            _master = new ModbusEthernetMaster(ipAddress, port);

            if (_master.Connect())
                return;

            SetButtonState(false);
            MessageBox.Show("Failed to connect to the socket.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            SetButtonState(false);
            if (_master != null)
            {
                _master.Disconnect();
                _master = null;
            }
            foreach (TextBoxModel item in tbms) item.TextBox.Text = "";
        }

        private void Btn_Read_Click(object sender, EventArgs e)
        {
            //Modbus TCP 单次读保持寄存器最大可以请求 125 个寄存器（250 字节）
            //在 Modbus 协议中，1 个寄存器（Register）固定占 2 个字节（16 位）
            //PLC 中DB块中的偏移量最大是 68.0，最后一个类型是LReal，占8个字节，总共是76个字节，所以读取的寄存器数量是 76/2=38
            //一次性全部读取
            //byte[] bytes = _master.ReadHoldingRegistersToByte(1, 0, 38);
            //if (bytes != null && bytes.Length == 76)
            //{
            //    SetTextBoxValue(bytes);
            //}



            //指定读取数据
            //假如读取DInt 数据类型，偏移量是20.0，占4个字节(2个寄存器)，起始地址是 20/2=10(对应40011)，数量是2
            //_master.ReadHoldingRegistersToByte(1, 10, 2);



            //循环分段读取，每次读取10个寄存器，返回20个字节
            int totalBytes = 76;  // 总字节数
            int totalRegisters = 38;  // 总寄存器数量
            int blockSize = 10;  //分段读取的寄存器数量
            byte[] result = new byte[totalBytes];
            for (int offset = 0; offset < totalRegisters; offset += blockSize)
            {
                ushort count = (ushort)Math.Min(blockSize, totalRegisters - offset);
                byte[] bytes = _master.ReadHoldingRegistersToByte(1, (ushort)offset, count);
                Buffer.BlockCopy(bytes, 0, result, offset * 2, bytes.Length);
            }
            if (result != null && result.Length > 0)
            {
                SetTextBoxValue(result);
            }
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
                ushort startAddress = 0;
                byte[] bytes = null;

                //3个bool 和 3个byte 总共4个字节，占两个寄存器，起始偏移是0.0，起始地址是0
                if ((int)selectWrite.DataType <= 1)  
                {
                    startAddress = 0;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 2);
                    if(selectWrite.DataType == DataType.Bool)
                    {
                        DataConvert.WriteBoolToByteArray(bytes, selectWrite.ByteOffset, selectWrite.BitOffset, Tb_Value.GetTextToBool());
                    }
                    else
                    {
                        DataConvert.WriteByteToByteArray(bytes, selectWrite.ByteOffset, Tb_Value.GetTextToByte());
                    }
                }
                //3个short 总共6个字节，占3个寄存器，起始偏移是4.0，起始地址是2
                else if (selectWrite.DataType == DataType.Short)
                {
                    startAddress = 2;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 3);
                    DataConvert.WriteShortToByteArray(bytes, selectWrite.ByteOffset - 4, Tb_Value.GetTextToShort());
                }
                //3个ushort 总共6个字节，占3个寄存器，起始偏移是10.0，起始地址是5
                else if (selectWrite.DataType == DataType.UShort)
                {
                    startAddress = 5;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 3);
                    DataConvert.WriteUShortToByteArray(bytes, selectWrite.ByteOffset - 10, Tb_Value.GetTextToUShort());
                }
                //3个int 总共12个字节，占6个寄存器，起始偏移是16.0，起始地址是8
                else if (selectWrite.DataType == DataType.Int)
                {
                    startAddress = 8;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 6);
                    DataConvert.WriteIntToByteArray(bytes, selectWrite.ByteOffset - 16, Tb_Value.GetTextToInt());
                }
                //3个uint 总共12个字节，占6个寄存器，起始偏移是28.0，起始地址是14
                else if (selectWrite.DataType == DataType.UInt)
                {
                    startAddress = 14;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 6);
                    DataConvert.WriteUIntToByteArray(bytes, selectWrite.ByteOffset - 28, Tb_Value.GetTextToUInt());
                }
                //3个float 总共12个字节，占6个寄存器，起始偏移是40.0，起始地址是20
                else if (selectWrite.DataType == DataType.Float)
                {
                    startAddress = 20;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 6);
                    DataConvert.WriteFloatToByteArray(bytes, selectWrite.ByteOffset - 40, Tb_Value.GetTextFloat());
                }
                //3个double 总共24个字节，占12个寄存器，起始偏移是52.0，起始地址是26
                else if (selectWrite.DataType == DataType.Double)
                {
                    startAddress = 26;
                    bytes = _master.ReadHoldingRegistersToByte(1, startAddress, 12);
                    DataConvert.WriteDoubleToByteArray(bytes, selectWrite.ByteOffset - 52, Tb_Value.GetTextDouble());
                }
                _master.WriteMultipleRegisters(1, startAddress, bytes);
                MessageBox.Show("写入成功");
                //重新读取数据
                Btn_Read_Click(null, null);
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


        private void SetTextBoxValue(byte[] bytes)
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
        }

        private void SetButtonState(bool isConnected)
        {
            Btn_Connect.Enabled = !isConnected;
            Btn_DisConnect.Enabled = isConnected;
            Btn_Read.Enabled = isConnected;
            Btn_Write.Enabled = isConnected;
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

        
    }
}
