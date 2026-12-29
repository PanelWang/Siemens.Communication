using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siemens.S7Core
{
    public class S7Client
    {
        private Plc plc = null;

        /// <summary>
        /// PLC的 CPU类型
        /// </summary>
        public CpuType CpuType { get; set; }
        /// <summary>
        /// PLC的 IP地址
        /// </summary>
        public string IpAddress { get; set; }
        /// <summary>
        /// PLC的 机架号
        /// </summary>
        public short Rack { get; set; }
        /// <summary>
        /// PLC的 插槽号
        /// </summary>
        public short Slot { get; set; }

        public S7Client(CpuType cpuType, string ipAddress, short rack, short slot)
        {
            CpuType = cpuType;
            IpAddress = ipAddress;
            Rack = rack;
            Slot = slot;
        }

        public void Connect()
        {
            plc = new Plc(CpuType, IpAddress, Rack, Slot);
            plc.ReadTimeout = 2000;
            plc.WriteTimeout = 2000;
            plc.Open();
        }

        public void Disconnect()
        {
            if (plc != null && plc.IsConnected)
            {
                plc.Close();
            }
        }

        /// <summary>
        /// Input strings like "DB1.DBX0.0", "DB20.DBD200","DB20.DBW0", "MB20", "M0.0","MW0","T45", etc.
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public object ReadSingle(string address)
        {
            if (plc != null && plc.IsConnected)
            {
                return plc.Read(address);
            }
            else
            {
                throw new InvalidOperationException("PLC is not connected.");
            }
        }

        public bool ReadBool(string address)
        {
            return Convert.ToBoolean(ReadSingle(address));
        }

        public short ReadShort(string address)
        {
            return Convert.ToInt16(ReadSingle(address));
        }

        public ushort ReadUShort(string address)
        {
            return Convert.ToUInt16(ReadSingle(address));
        }

        public int ReadInt(string address)
        {
            return Convert.ToInt32(ReadSingle(address));
        }

        public uint ReadUInt(string address)
        {
            return Convert.ToUInt32(ReadSingle(address));
        }

        public float ReadFloat(string address)
        {
            return Convert.ToUInt32(ReadSingle(address)).ConvertToFloat();
        }

        public byte[] ReadBytes(DataType dataType, int db, int startByteAddr, int count)
        {
            if (plc != null && plc.IsConnected)
            {
                return plc.ReadBytes(dataType, db, startByteAddr, count);
            }
            else
            {
                throw new InvalidOperationException("PLC is not connected.");
            }
        }

        public void WriteSingle(string address, object value)
        {
            if (plc != null && plc.IsConnected)
            {
                plc.Write(address, value);
            }
            else
            {
                throw new InvalidOperationException("PLC is not connected.");
            }
        }

        public void WriteBytes(DataType dataType, int db, int startByteAddr, byte[] value)
        {
            if (plc != null && plc.IsConnected)
            {
                plc.WriteBytes(dataType, db, startByteAddr, value);
            }
            else
            {
                throw new InvalidOperationException("PLC is not connected.");
            }
        }

        public T ReadClass<T>(int db, int startByteAddr = 0) where T : class, new()
        {
            if (plc != null && plc.IsConnected)
            {
                return plc.ReadClass<T>(db, startByteAddr);
            }
            else
            {
                throw new InvalidOperationException("PLC is not connected.");
            }
        }
    }
}
