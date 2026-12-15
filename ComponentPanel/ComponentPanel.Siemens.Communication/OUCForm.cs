using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ComponentPanel.Siemens.Communication
{
    public partial class OUCForm : Form
    {
        private Socket client;
        private const int bufferLength = 1_024;
        private const int dataLength = 124;
        private byte[] recebuffer = new byte[bufferLength];
        private byte[] sendBuffer = new byte[dataLength];
        private ArraySegment<byte> sendSegment = new ArraySegment<byte>(new byte[dataLength]);
        private TextBoxModel[] tbms = null;
        private TextBoxModel selectWrite = null;
        private static bool isReceiving = true;

        public OUCForm()
        {
            InitializeComponent();

            //避免在窗体加载时出现闪烁
            this.SuspendLayout();
            P_Content.Visible = false;
        }

        private void OUCForm_Shown(object sender, EventArgs e)
        {
            P_Content.Visible = true;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void OUCForm_Load(object sender, EventArgs e)
        {
            Cb_Type.SelectedIndex = 0;
            EnableButton(false);

            LoadTextBoxCollection();
        }

        private void Btn_Connect_Click(object sender, System.EventArgs e)
        {
            isReceiving = true;
            Btn_Connect.Enabled = false;

            string ip = Tb_IP.Text.Trim();
            int port = int.Parse(Tb_Port.Text.Trim());
            IPEndPoint ipep = new IPEndPoint(IPAddress.Parse(ip), port);

            client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            _ = ConnectAsync(ipep);
        }

        private void Btn_DisConnect_Click(object sender, System.EventArgs e)
        {
            isReceiving = false;
            try { client.Shutdown(SocketShutdown.Both); } catch { }
            client.Close();
            EnableButton(false);

            //重置显示
            foreach (TextBoxModel item in tbms)
            {
                item.TextBox.Text = "";
            }
        }

        private void Btn_Write_Click(object sender, System.EventArgs e)
        {
            string value = Tb_Value.Text.Trim();
            if(string.IsNullOrEmpty(value))
            {
                MessageBox.Show("请输入要写入的值。");
                return;
            }
            if(sendSegment == null || sendSegment.Count == 0)
            {
                MessageBox.Show("等待数据重新写入");
                return;
            }

            try
            {
                switch (selectWrite.DataType)
                {
                    case DataType.Bool:
                        DataConvert.WriteBoolToByteArray(sendSegment, selectWrite.ByteOffset, selectWrite.BitOffset, bool.Parse(value));
                        break;
                    case DataType.Byte:
                        DataConvert.WriteByteToByteArray(sendSegment, selectWrite.ByteOffset, byte.Parse(value));
                        break;
                    case DataType.Short:
                        DataConvert.WriteShortToByteArray(sendSegment, selectWrite.ByteOffset, short.Parse(value));
                        break;
                    case DataType.UShort:
                        DataConvert.WriteUShortToByteArray(sendSegment, selectWrite.ByteOffset, ushort.Parse(value));
                        break;
                    case DataType.Int:
                        DataConvert.WriteIntToByteArray(sendSegment, selectWrite.ByteOffset, int.Parse(value));
                        break;
                    case DataType.UInt:
                        DataConvert.WriteUIntToByteArray(sendSegment, selectWrite.ByteOffset, uint.Parse(value));
                        break;
                    case DataType.Long:
                        DataConvert.WriteLongToByteArray(sendSegment, selectWrite.ByteOffset, long.Parse(value));
                        break;
                    case DataType.ULong:
                        DataConvert.WriteULongToByteArray(sendSegment, selectWrite.ByteOffset, ulong.Parse(value));
                        break;
                    case DataType.Float:
                        DataConvert.WriteFloatToByteArray(sendSegment, selectWrite.ByteOffset, float.Parse(value));
                        break;
                    case DataType.Double:
                        DataConvert.WriteDoubleToByteArray(sendSegment, selectWrite.ByteOffset, double.Parse(value));
                        break;
                }

                client.Send(sendSegment.Array, sendSegment.Offset, sendSegment.Count, SocketFlags.None);
                sendSegment = new ArraySegment<byte>(sendBuffer);
                MessageBox.Show("写入成功");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("写入PLC数据异常，" + ex.Message);
            }
        }

        private async Task ConnectAsync(IPEndPoint ipep)
        {
            try
            {
                await client.ConnectAsync(ipep);

                EnableButton(true);

                await ReceiveAsync();
            }
            catch (System.Exception ex)
            {
                EnableButton(false);
                throw ex;
            }
        }

        private async Task ReceiveAsync()
        {
            int total = 0;
            var segment = new System.ArraySegment<byte>(recebuffer);
            while (isReceiving)
            {
                try
                {
                    int length = await client.ReceiveAsync(segment, SocketFlags.None);
                    if(length == 0)
                        break;

                    total = total + length;
                    if(total >= dataLength)
                    {
                        var result = new ArraySegment<byte>(recebuffer, 0, dataLength);
                        if(sendSegment.Count == 0)
                        {
                            Buffer.BlockCopy(result.Array, result.Offset,sendSegment.Array, sendSegment.Offset,sendSegment.Count);
                        }
                        await UpdateAsync(result);
                        total = 0;

                        if (sendBuffer == null)
                        {
                            sendBuffer = new byte[result.Count];
                            Buffer.BlockCopy(segment.Array, segment.Offset, sendBuffer, 0, segment.Count);
                        }
                        segment = new ArraySegment<byte>(recebuffer);
                    }
                    else
                    {
                        segment = new ArraySegment<byte>(recebuffer, total, recebuffer.Length - total);
                    }
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.OperationAborted ||
                                         ex.SocketErrorCode == SocketError.Interrupted)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("接收PLC数据异常，" + ex.Message);
                    break;
                }
            }
        }

        private Task UpdateAsync(ArraySegment<byte> segment)
        {
            if (this.IsDisposed) return Task.CompletedTask;

            this.SafeInvoke(() =>
            {
                foreach (TextBoxModel item in tbms)
                {
                    switch (item.DataType)
                    {
                        case DataType.Bool:
                            item.TextBox.Text = DataConvert.GetBoolFromByteArray(segment, item.ByteOffset, item.BitOffset).ToString();
                            break;
                        case DataType.Byte:
                            item.TextBox.Text = DataConvert.GetByteFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.Short:
                            item.TextBox.Text = DataConvert.GetShortFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.UShort:
                            item.TextBox.Text = DataConvert.GetUShortFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.Int:
                            item.TextBox.Text = DataConvert.GetIntFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.UInt:
                            item.TextBox.Text = DataConvert.GetUIntFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.Long:
                            item.TextBox.Text = DataConvert.GetLongFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.ULong:
                            item.TextBox.Text = DataConvert.GetULongFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.Float:
                            item.TextBox.Text = DataConvert.GetFloatFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                        case DataType.Double:
                            item.TextBox.Text = DataConvert.GetDoubleFromByteArray(segment, item.ByteOffset).ToString();
                            break;
                    }
                }
            });

            return Task.CompletedTask;
        }

        private void LoadTextBoxCollection()
        {
            tbms = Gb_Data.Controls.OfType<TextBox>().OrderBy(tb => tb.TabIndex).Select(tb => new TextBoxModel { TextBox = tb }).ToArray();
            foreach (TextBoxModel item in tbms)
            {
                int[] parts = item.TextBox.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
                item.DataType = (DataType)parts[0];
                item.Index = parts[1];
                item.ByteOffset = parts[2];
                item.BitOffset = parts[3];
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
            });
        }

        private void TextBox_Click(object sender, EventArgs e)
        {
            var tb = sender as TextBox;
            int[] parts = tb.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
            DataType type = (DataType)parts[0];
            selectWrite = tbms.Where(p=>p.DataType == type && p.Index == parts[1]).Single();
            Lb_Message.Text = $"类型为【{type}】的第 {parts[1]} 个 文本框";
            Cb_Type.SelectedIndex = parts[0];
        }

        
    }
}
