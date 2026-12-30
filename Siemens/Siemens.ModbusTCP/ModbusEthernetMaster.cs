using Modbus.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Siemens.ModbusTCP
{
    public class ModbusEthernetMaster
    {
        private TcpClient _tcpClient;
        private IPEndPoint _iPEndPoint;
        private IModbusMaster _modbusMaster;

        private ModbusEthernetMaster() { }
        public ModbusEthernetMaster(string ipAddress, int port)
        {
            _iPEndPoint = new IPEndPoint(IPAddress.Parse(ipAddress), port);
        }
        /// <summary>
        /// 创建主站连接
        /// </summary>
        public bool Connect()
        {
            try
            {
                _tcpClient = new TcpClient();
                _tcpClient.Connect(_iPEndPoint);

                var factory = new ModbusFactory();
                _modbusMaster = factory.CreateMaster(_tcpClient);

                _modbusMaster.Transport.ReadTimeout = 500;
                _modbusMaster.Transport.WriteTimeout = 500;
                _modbusMaster.Transport.Retries = 0;
                _modbusMaster.Transport.WaitToRetryMilliseconds = 0;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 断开主站连接
        /// </summary>
        public void Disconnect()
        {
            if (_tcpClient != null)
            {
                _tcpClient.Close();
                _tcpClient.Dispose();
            }

            if (_modbusMaster != null)
                _modbusMaster.Dispose();
        }

        /// <summary>
        /// 1读取输出线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取输出线圈数量</param>
        public bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return _modbusMaster.ReadCoils(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 1.1读取输出线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取输出线圈数量</param>
        public async Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return await _modbusMaster.ReadCoilsAsync(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 2读取输入线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取输入线圈数量</param>
        public bool[] ReadInputs(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return _modbusMaster.ReadInputs(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 2.1读取输入线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取输入线圈数量</param>
        public async Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return await _modbusMaster.ReadInputsAsync(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 3读取保持寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public ushort[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return _modbusMaster.ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 3.1读取保持寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public byte[] ReadHoldingRegistersToByte(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);
            return UshortToByte(data);
        }
        /// <summary>
        /// 3.2读取保持寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public async Task<ushort[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return await _modbusMaster.ReadHoldingRegistersAsync(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 3.3读取保持寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public async Task<byte[]> ReadHoldingRegistersToByteAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = await ReadHoldingRegistersAsync(slaveAddress, startAddress, numberOfPoints);
            return UshortToByte(data);
        }
        /// <summary>
        /// 4读取输入寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return _modbusMaster.ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 4.1读取输入寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public byte[] ReadInputRegistersToByte(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);
            return UshortToByte(data);
        }
        /// <summary>
        /// 4.2读取输入寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public async Task<ushort[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            return await _modbusMaster.ReadInputRegistersAsync(slaveAddress, startAddress, numberOfPoints);
        }
        /// <summary>
        /// 4.3读取输入寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">读取保持寄存器数量</param>
        public async Task<byte[]> ReadInputRegistersToByteAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = await ReadInputRegistersAsync(slaveAddress, startAddress, numberOfPoints);
            return UshortToByte(data);
        }
        /// <summary>
        /// 5预置单个线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="coilAddress">线圈地址</param>
        /// <param name="value">线圈状态</param>
        public void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            _modbusMaster.WriteSingleCoil(slaveAddress, coilAddress, value);
        }
        /// <summary>
        /// 5.1预置单个线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="coilAddress">线圈地址</param>
        /// <param name="value">线圈状态</param>
        public async Task WriteSingleCoilAsync(byte slaveAddress, ushort coilAddress, bool value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            await _modbusMaster.WriteSingleCoilAsync(slaveAddress, coilAddress, value);
        }
        /// <summary>
        /// 6预置多个线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="value">线圈状态</param>
        public void WriteMultipleCoils(byte slaveAddress, ushort startAddress, bool[] value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            _modbusMaster.WriteMultipleCoils(slaveAddress, startAddress, value);
        }
        /// <summary>
        /// 6.1预置多个线圈状态
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="value">线圈状态</param>
        public async Task WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            await _modbusMaster.WriteMultipleCoilsAsync(slaveAddress, startAddress, value);
        }
        /// <summary>
        /// 7预置单个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="registerAddress">寄存器地址</param>
        /// <param name="value">寄存器数据</param>
        public void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            _modbusMaster.WriteSingleRegister(slaveAddress, registerAddress, value);
        }
        /// <summary>
        /// 7.1预置单个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="registerAddress">寄存器地址</param>
        /// <param name="value">寄存器数据</param>
        public async Task WriteSingleRegisterAsync(byte slaveAddress, ushort registerAddress, ushort value)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            await _modbusMaster.WriteSingleRegisterAsync(slaveAddress, registerAddress, value);
        }
        /// <summary>
        /// 8预置多个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">寄存器数据</param>
        public void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] values)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            _modbusMaster.WriteMultipleRegisters(slaveAddress, startAddress, values);
        }
        /// <summary>
        /// 8.1预置多个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">寄存器数据</param>
        public void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, byte[] values)
        {
            ushort[] data = ByteToUshort(values);
            WriteMultipleRegisters(slaveAddress, startAddress, data);
        }
        /// <summary>
        /// 8.2预置多个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">寄存器数据</param>
        public async Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] values)
        {
            if (_modbusMaster == null)
            {
                throw new InvalidOperationException("Modbus master is not connected.");
            }
            await _modbusMaster.WriteMultipleRegistersAsync(slaveAddress, startAddress, values);
        }
        /// <summary>
        /// 8.3预置多个寄存器数据
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">寄存器数据</param>
        public async Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, byte[] values)
        {
            ushort[] data = ByteToUshort(values);
            await WriteMultipleRegistersAsync(slaveAddress, startAddress, data);
        }


        private byte[] UshortToByte(ushort[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("the data read is empty");

            byte[] result = new byte[data.Length * 2];
            for (int i = 0; i < data.Length; i++)
            {
                result[i * 2] = (byte)(data[i] >> 8);
                result[i * 2 + 1] = (byte)(data[i] & 0xFF);
            }
            return result;
        }

        private ushort[] ByteToUshort(byte[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("the data read is empty");
            if (data.Length % 2 != 0)
                throw new ArgumentException("The length of the byte array must be even.");
            ushort[] result = new ushort[data.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (ushort)((data[i * 2] << 8) | data[i * 2 + 1]);
            }
            return result;
        }
    }
}
