using Modbus.Core.Extensions.Functions;
using System;

namespace Siemens.ModbusTCP
{
    /// <summary>
    /// 数据转换
    /// </summary>
    public static class DataConvert
    {
        /// <summary>
        /// 获取Bool类型数据
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="bitOffset">位偏移量</param>
        public static bool GetBoolFromByteArray(byte[] bytes, int byteOffset,int bitOffset)
        {
            if(IsInvalidDataOrOffset(bytes, 1, byteOffset, bitOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            return (bytes[byteOffset] & (1 << bitOffset)) != 0;
        }

        public static void WriteBoolToByteArray(byte[] bytes, int byteOffset, int bitOffset, bool value)
        {
            if (IsInvalidDataOrOffset(bytes, 1, byteOffset, bitOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte mask = (byte)(1 << bitOffset);
            if (value)
            {
                bytes[byteOffset] |= mask;
            }
            else
            {
                bytes[byteOffset] &= (byte)~mask;
            }
        }


        public static ushort ToRegister(bool value)
        {
            return value ? (ushort)1 : (ushort)0;
        }

        /// <summary>
        /// 获取Byte类型数据
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        public static byte GetByteFromByteArray(byte[] bytes, int byteOffset)
        {
            if (IsInvalidDataOrOffset(bytes, 1, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            return bytes[byteOffset];
        }

        public static void WriteByteToByteArray(byte[] bytes, int byteOffset, byte value)
        {
            if (IsInvalidDataOrOffset(bytes, 1, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            bytes[byteOffset] = value;
        }

        public static ushort ToRegister(byte value)
        {
            return value;
        }

        /// <summary>
        /// 获取Short类型数据
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static short GetShortFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((short)GetUShortFromByteArray(bytes, byteOffset, dataFormat));
        }

        public static ushort ToRegister(short value)
        {
            return unchecked((ushort)value);
        }

        /// <summary>
        /// 获取UShort类型数据
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static ushort GetUShortFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 2, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte b0 = bytes[byteOffset];
            byte b1 = bytes[byteOffset + 1];

            return dataFormat == DataFormat.ABCD ? (ushort)((b0 << 8) | b1) : (ushort)((b1 << 8) | b0);
        }

        public static void WriteUShortToByteArray(byte[] bytes, int byteOffset, ushort value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 2, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            if (dataFormat == DataFormat.ABCD)
            {
                bytes[byteOffset] = (byte)(value >> 8);
                bytes[byteOffset + 1] = (byte)(value & 0xFF);
            }
            else
            {
                bytes[byteOffset] = (byte)(value & 0xFF);
                bytes[byteOffset + 1] = (byte)(value >> 8);
            }
        }

        public static void WriteShortToByteArray(byte[] bytes, int byteOffset, short value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUShortToByteArray(bytes, byteOffset, unchecked((ushort)value), dataFormat);
        }

        /// <summary>
        /// 获取Int类型数据
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static int GetIntFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((int)GetUIntFromByteArray(bytes, byteOffset, dataFormat));
        }

        public static ushort[] ToRegister(int value, DataFormat dataFormat = DataFormat.ABCD)
        {
            return ToRegisters(unchecked((uint)value), dataFormat);
        }

        /// <summary>
        /// 获取UInt类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static uint GetUIntFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 4, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte b0 = bytes[byteOffset];
            byte b1 = bytes[byteOffset + 1];
            byte b2 = bytes[byteOffset + 2];
            byte b3 = bytes[byteOffset + 3];

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    return ((uint)b0 << 24) | ((uint)b1 << 16) | ((uint)b2 << 8) | b3;
                case DataFormat.BADC:
                    return ((uint)b1 << 24) | ((uint)b0 << 16) | ((uint)b3 << 8) | b2;
                case DataFormat.CDAB:
                    return ((uint)b2 << 24) | ((uint)b3 << 16) | ((uint)b0 << 8) | b1;
                default:
                    return ((uint)b3 << 24) | ((uint)b2 << 16) | ((uint)b1 << 8) | b0;
            }
        }

        public static void WriteUIntToByteArray(byte[] bytes, int byteOffset, uint value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 4, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte b0 = (byte)(value >> 24);
            byte b1 = (byte)(value >> 16);
            byte b2 = (byte)(value >> 8);
            byte b3 = (byte)(value & 0xFF);

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    bytes[byteOffset] = b0;
                    bytes[byteOffset + 1] = b1;
                    bytes[byteOffset + 2] = b2;
                    bytes[byteOffset + 3] = b3;
                    break;

                case DataFormat.BADC:
                    bytes[byteOffset] = b1;
                    bytes[byteOffset + 1] = b0;
                    bytes[byteOffset + 2] = b3;
                    bytes[byteOffset + 3] = b2;
                    break;

                case DataFormat.CDAB:
                    bytes[byteOffset] = b2;
                    bytes[byteOffset + 1] = b3;
                    bytes[byteOffset + 2] = b0;
                    bytes[byteOffset + 3] = b1;
                    break;

                default: // DCBA
                    bytes[byteOffset] = b3;
                    bytes[byteOffset + 1] = b2;
                    bytes[byteOffset + 2] = b1;
                    bytes[byteOffset + 3] = b0;
                    break;
            }
        }

        public static void WriteIntToByteArray(byte[] bytes, int byteOffset, int value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUIntToByteArray(bytes, byteOffset, unchecked((uint)value), dataFormat);
        }

        public static ushort[] ToRegisters(uint value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ushort high = (ushort)(value >> 16);   // 高 16 位
            ushort low = (ushort)(value & 0xFFFF); // 低 16 位

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    return new[] { high, low };
                case DataFormat.BADC:
                    return new[] { low, high };
                case DataFormat.CDAB:
                    return new[] { SwapBytes(high), SwapBytes(low) };
                case DataFormat.DCBA:
                    return new[] { SwapBytes(low), SwapBytes(high) };
                default:
                    throw new ArgumentOutOfRangeException(nameof(dataFormat));
            }
        }

        /// <summary>
        /// 获取long类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static long GetLongFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((long)GetULongFromByteArray(bytes, byteOffset, dataFormat));
        }

        public static void WriteULongToByteArray(byte[] bytes, int byteOffset, ulong value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 8, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte b0 = (byte)(value >> 56);
            byte b1 = (byte)(value >> 48);
            byte b2 = (byte)(value >> 40);
            byte b3 = (byte)(value >> 32);
            byte b4 = (byte)(value >> 24);
            byte b5 = (byte)(value >> 16);
            byte b6 = (byte)(value >> 8);
            byte b7 = (byte)(value & 0xFF);

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    bytes[byteOffset] = b0;
                    bytes[byteOffset + 1] = b1;
                    bytes[byteOffset + 2] = b2;
                    bytes[byteOffset + 3] = b3;
                    bytes[byteOffset + 4] = b4;
                    bytes[byteOffset + 5] = b5;
                    bytes[byteOffset + 6] = b6;
                    bytes[byteOffset + 7] = b7;
                    break;
                case DataFormat.BADC:
                    bytes[byteOffset] = b1;
                    bytes[byteOffset + 1] = b0;
                    bytes[byteOffset + 2] = b3;
                    bytes[byteOffset + 3] = b2;
                    bytes[byteOffset + 4] = b5;
                    bytes[byteOffset + 5] = b4;
                    bytes[byteOffset + 6] = b7;
                    bytes[byteOffset + 7] = b6;
                    break;
                case DataFormat.CDAB:
                    bytes[byteOffset] = b2;
                    bytes[byteOffset + 1] = b3;
                    bytes[byteOffset + 2] = b0;
                    bytes[byteOffset + 3] = b1;
                    bytes[byteOffset + 4] = b6;
                    bytes[byteOffset + 5] = b7;
                    bytes[byteOffset + 6] = b4;
                    bytes[byteOffset + 7] = b5;
                    break;
                default:
                    bytes[byteOffset] = b7;
                    bytes[byteOffset + 1] = b6;
                    bytes[byteOffset + 2] = b5;
                    bytes[byteOffset + 3] = b4;
                    bytes[byteOffset + 4] = b3;
                    bytes[byteOffset + 5] = b2;
                    bytes[byteOffset + 6] = b1;
                    bytes[byteOffset + 7] = b0;
                    break;
            }
        }

        public static void WriteLongToByteArray(byte[] bytes, int byteOffset, long value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteULongToByteArray(bytes, byteOffset, unchecked((ulong)value), dataFormat);
        }

        public static ushort[] ToRegisters(ulong value, DataFormat dataFormat = DataFormat.ABCD)
        {
            uint high = (uint)(value >> 32);          // 高 32 位
            uint low = (uint)(value & 0xFFFFFFFF);   // 低 32 位
            var highRegs = ToRegisters(high, dataFormat);   // 各拆成 2 个 ushort
            var lowRegs = ToRegisters(low, dataFormat);
            return new[] { highRegs[0], highRegs[1], lowRegs[0], lowRegs[1] };
        }

        /// <summary>
        /// 获取Ulong类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static ulong GetULongFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (IsInvalidDataOrOffset(bytes, 8, byteOffset))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            byte b0 = bytes[byteOffset];
            byte b1 = bytes[byteOffset + 1];
            byte b2 = bytes[byteOffset + 2];
            byte b3 = bytes[byteOffset + 3];
            byte b4 = bytes[byteOffset + 4];
            byte b5 = bytes[byteOffset + 5];
            byte b6 = bytes[byteOffset + 6];
            byte b7 = bytes[byteOffset + 7];

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    return ((ulong)b0 << 56) | ((ulong)b1 << 48) | ((ulong)b2 << 40) | ((ulong)b3 << 32)
                         | ((ulong)b4 << 24) | ((ulong)b5 << 16) | ((ulong)b6 << 8) | b7;
                case DataFormat.BADC:
                    return ((ulong)b1 << 56) | ((ulong)b0 << 48) | ((ulong)b3 << 40) | ((ulong)b2 << 32)
                         | ((ulong)b5 << 24) | ((ulong)b4 << 16) | ((ulong)b7 << 8) | b6;
                case DataFormat.CDAB:
                    return ((ulong)b2 << 56) | ((ulong)b3 << 48) | ((ulong)b0 << 40) | ((ulong)b1 << 32)
                         | ((ulong)b6 << 24) | ((ulong)b7 << 16) | ((ulong)b4 << 8) | b5;
                //  64位时，按 32 位双字为单位整体交换，一般 PLC 和工业协议里 64 位数据较少见，常见还是 16/32 位
                //  return ((ulong)b4 << 56) | ((ulong)b5 << 48) | ((ulong)b6 << 40) | ((ulong)b7 << 32)
                //|         ((ulong)b0 << 24) | ((ulong)b1 << 16) | ((ulong)b2 << 8) | b3;
                default:
                    return ((ulong)b7 << 56) | ((ulong)b6 << 48) | ((ulong)b5 << 40) | ((ulong)b4 << 32)
                         | ((ulong)b3 << 24) | ((ulong)b2 << 16) | ((ulong)b1 << 8) | b0;
            }
        }

        public static ushort[] ToRegisters(long value, DataFormat dataFormat = DataFormat.ABCD) => ToRegisters(unchecked((ulong)value), dataFormat);

        /// <summary>
        /// 获取Float类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static unsafe float GetFloatFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            uint bits = GetUIntFromByteArray(bytes, byteOffset, dataFormat);

            //不使用 unsafe 时使用
            //return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0)
            return *(float*)&bits;
        }

        public static unsafe void WriteFloatToByteArray(byte[] bytes, int byteOffset, float value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUIntToByteArray(bytes, byteOffset, *(uint*)&value, dataFormat);
        }

        public static ushort[] ToRegisters(float value, DataFormat dataFormat = DataFormat.ABCD)
        {
            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);
            return ToRegisters(bits, dataFormat);
        }

        /// <summary>
        /// 获取Double类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static unsafe double GetDoubleFromByteArray(byte[] bytes, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            ulong bits = GetULongFromByteArray(bytes, byteOffset, dataFormat);

            //不使用 unsafe 时使用
            //return BitConverter.ToDouble(BitConverter.GetBytes(bits), 0)
            return *(double*)&bits;
        }

        public static unsafe void WriteDoubleToByteArray(byte[] bytes, int byteOffset, double value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteULongToByteArray(bytes, byteOffset, *(ulong*)&value, dataFormat);
        }

        public static ushort[] ToRegisters(double value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ulong bits = BitConverter.ToUInt64(BitConverter.GetBytes(value), 0);
            // 按 32 位拆成两组，每组再按枚举处理
            uint high = (uint)(bits >> 32);
            uint low = (uint)(bits & 0xFFFFFFFF);
            var highRegs = ToRegisters(high, dataFormat);
            var lowRegs = ToRegisters(low, dataFormat);
            // 注意：double 的 4 寄存器排列比 32 位复杂，
            // 部分设备将高 32 位和低 32 位分别按同一字序排列，此处按此常见约定
            return new[] { highRegs[0], highRegs[1], lowRegs[0], lowRegs[1] };
        }


        private static bool IsInvalidDataOrOffset(byte[] bytes, int length, int byteOffset, int bitOffset = 0)
        {
            if (bytes == null) return true;
            if (byteOffset < 0 || length <= 0) return true;
            if (byteOffset + length > bytes.Length) return true;
            if (bitOffset < 0 || bitOffset > 7) return true;
            return false;
        }

        private static ushort SwapBytes(ushort v) => (ushort)((v >> 8) | (v << 8));

    }
}
