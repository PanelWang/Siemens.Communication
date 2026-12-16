using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.Siemens.Communication
{
    public partial class OUCForm : Form
    {
        private Socket client;
        private const int bufferLength = 1_024;
        private const int dataLength = 124;
        private int receiveTotal = 0;
        private byte[] lastFrame = new byte[dataLength];
        private byte[] recebuffer = new byte[bufferLength];
        private TextBoxModel[] tbms = null;
        private TextBoxModel selectWrite = null;
        private bool isReceiving = true;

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

        /// <summary>
        /// telnet 192.168.137.9 2000  是否是通的，2000 是PLC程序设置的端口号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Connect_Click(object sender, System.EventArgs e)
        {
            isReceiving = true;
            Btn_Connect.Enabled = false;

            string ip = Tb_IP.Text.Trim();
            int port = int.Parse(Tb_Port.Text.Trim());
            if(string.IsNullOrEmpty(ip) || port == 0)
            {
                MessageBox.Show("请输入正确的IP地址和端口号。");
                Btn_Connect.Enabled = true;
                return;
            }
            IPEndPoint ipep = new IPEndPoint(IPAddress.Parse(ip), port);

            client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            _ = ConnectAsync(ipep);
        }

        private void Btn_DisConnect_Click(object sender, System.EventArgs e)
        {
            isReceiving = false;
            try { client?.Shutdown(SocketShutdown.Both); } catch { }
            client?.Close();

            Array.Clear(recebuffer, 0, recebuffer.Length);
            Array.Clear(lastFrame, 0, lastFrame.Length);
            receiveTotal = 0;

            EnableButton(false);
            foreach (TextBoxModel item in tbms) item.TextBox.Text = "";
        }

        private void Btn_Write_Click(object sender, System.EventArgs e)
        {
            string value = Tb_Value.Text.Trim();
            if(string.IsNullOrEmpty(value))
            {
                MessageBox.Show("请输入要写入的值。");
                return;
            }
            byte[] frameToSend = (byte[])lastFrame.Clone();

            try
            {
                switch (selectWrite.DataType)
                {
                    case DataType.Bool:
                        DataConvert.WriteBoolToByteArray(frameToSend, selectWrite.ByteOffset, selectWrite.BitOffset, bool.Parse(value));
                        break;
                    case DataType.Byte:
                        DataConvert.WriteByteToByteArray(frameToSend, selectWrite.ByteOffset, byte.Parse(value));
                        break;
                    case DataType.Short:
                        DataConvert.WriteShortToByteArray(frameToSend, selectWrite.ByteOffset, short.Parse(value));
                        break;
                    case DataType.UShort:
                        DataConvert.WriteUShortToByteArray(frameToSend, selectWrite.ByteOffset, ushort.Parse(value));
                        break;
                    case DataType.Int:
                        DataConvert.WriteIntToByteArray(frameToSend, selectWrite.ByteOffset, int.Parse(value));
                        break;
                    case DataType.UInt:
                        DataConvert.WriteUIntToByteArray(frameToSend, selectWrite.ByteOffset, uint.Parse(value));
                        break;
                    case DataType.Long:
                        DataConvert.WriteLongToByteArray(frameToSend, selectWrite.ByteOffset, long.Parse(value));
                        break;
                    case DataType.ULong:
                        DataConvert.WriteULongToByteArray(frameToSend, selectWrite.ByteOffset, ulong.Parse(value));
                        break;
                    case DataType.Float:
                        DataConvert.WriteFloatToByteArray(frameToSend, selectWrite.ByteOffset, float.Parse(value));
                        break;
                    case DataType.Double:
                        DataConvert.WriteDoubleToByteArray(frameToSend, selectWrite.ByteOffset, double.Parse(value));
                        break;
                }

                client.Send(frameToSend, 0, frameToSend.Length, SocketFlags.None);
                lastFrame = frameToSend;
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
                MessageBox.Show("连接失败，" + ex.Message);
            }
        }

        private async Task ReceiveAsync()
        {
            while (isReceiving)
            {
                try
                {
                    var segment = new ArraySegment<byte>(recebuffer, receiveTotal, recebuffer.Length - receiveTotal);
                    int length = await client.ReceiveAsync(segment, SocketFlags.None);
                    if(length == 0)
                        break;

                    receiveTotal += length;

                    while (receiveTotal >= dataLength)
                    {
                        var frame = new byte[dataLength];
                        Buffer.BlockCopy(recebuffer, 0, frame, 0, dataLength);
                        lastFrame = frame;

                        await UpdateAsync(frame);

                        int remaining = receiveTotal - dataLength;
                        if (remaining > 0)
                            Buffer.BlockCopy(recebuffer, dataLength, recebuffer, 0, remaining);

                        receiveTotal = remaining;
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

        private Task UpdateAsync(byte[] bytes)
        {
            if (this.IsDisposed) return Task.CompletedTask;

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

            return Task.CompletedTask;
        }

        private void LoadTextBoxCollection()
        {
            tbms = Gb_Data.Controls.OfType<TextBox>().OrderBy(tb => tb.TabIndex).Select(tb => new TextBoxModel { TextBox = tb }).ToArray();
            foreach (TextBoxModel item in tbms)
            {
                int[] parts = item.TextBox.Tag.ToString().Split(':', '.').Select(int.Parse).ToArray();
                if(parts.Length == 4)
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

        private void OUCForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            isReceiving = false;
            try { client?.Shutdown(SocketShutdown.Both); } catch { }
            client?.Close();

            recebuffer = null;
            lastFrame = null;
            receiveTotal = 0;
        }
    }
}
