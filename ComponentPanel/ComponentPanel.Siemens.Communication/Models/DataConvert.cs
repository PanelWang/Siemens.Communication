using System;

namespace ComponentPanel.Siemens.Communication
{
    /// <summary>
    /// 数据转换
    /// </summary>
    public static class DataConvert
    {
        /// <summary>
        /// 获取Bool类型数据
        /// </summary>
        /// <param name="segment">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="bitOffset">位偏移量</param>
        public static bool GetBoolFromByteArray(ArraySegment<byte> segment, int byteOffset,int bitOffset)
        {
            if(CheckDataAndOffset(segment, byteOffset, 1))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            return (segment.Array[segment.Offset + byteOffset] & (1 << bitOffset)) != 0;
        }

        public static void WriteBoolToByteArray(ArraySegment<byte> segment, int byteOffset, int bitOffset, bool value)
        {
            if (CheckDataAndOffset(segment, byteOffset, 1))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            int index = segment.Offset + byteOffset;
            byte mask = (byte)(1 << bitOffset);
            if (value)
            {
                segment.Array[index] |= mask;
            }
            else
            {
                segment.Array[index] &= (byte)~mask;
            }
        }

        /// <summary>
        /// 获取Byte类型数据
        /// </summary>
        /// <param name="segment">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        public static byte GetByteFromByteArray(ArraySegment<byte> segment, int byteOffset)
        {
            if (CheckDataAndOffset(segment, byteOffset, 1))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            return segment.Array[segment.Offset + byteOffset];
        }
        
        public static void WriteByteToByteArray(ArraySegment<byte> segment, int byteOffset, byte value)
        {
            if (CheckDataAndOffset(segment, byteOffset, 1))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }
            segment.Array[segment.Offset + byteOffset] = value;
        }

        /// <summary>
        /// 获取Short类型数据
        /// </summary>
        /// <param name="segment">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static short GetShortFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((short)GetUShortFromByteArray(segment, byteOffset, dataFormat));
        }
        
        /// <summary>
        /// 获取UShort类型数据
        /// </summary>
        /// <param name="segment">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static ushort GetUShortFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 2))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;
            byte b0 = segment.Array[start];
            byte b1 = segment.Array[start + 1];

            return dataFormat == DataFormat.ABCD ? (ushort)((b0 << 8) | b1) : (ushort)((b1 << 8) | b0);
        }

        public static void WriteUShortToByteArray(ArraySegment<byte> segment, int byteOffset, ushort value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 2))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;
            if (dataFormat == DataFormat.ABCD)
            {
                segment.Array[start] = (byte)(value >> 8);
                segment.Array[start + 1] = (byte)(value & 0xFF);
            }
            else
            {
                segment.Array[start] = (byte)(value & 0xFF);
                segment.Array[start + 1] = (byte)(value >> 8);
            }
        }

        public static void WriteShortToByteArray(ArraySegment<byte> segment, int byteOffset, short value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUShortToByteArray(segment, byteOffset, unchecked((ushort)value), dataFormat);
        }

        /// <summary>
        /// 获取Int类型数据
        /// </summary>
        /// <param name="segment">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static int GetIntFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((int)GetUIntFromByteArray(segment, byteOffset, dataFormat));
        }
        /// <summary>
        /// 获取UInt类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static uint GetUIntFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 4))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;
            byte b0 = segment.Array[start];
            byte b1 = segment.Array[start + 1];
            byte b2 = segment.Array[start + 2];
            byte b3 = segment.Array[start + 3];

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

        public static void WriteUIntToByteArray(ArraySegment<byte> segment, int byteOffset, uint value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 4))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;

            byte b0 = (byte)(value >> 24);
            byte b1 = (byte)(value >> 16);
            byte b2 = (byte)(value >> 8);
            byte b3 = (byte)(value & 0xFF);

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    segment.Array[start] = b0;
                    segment.Array[start + 1] = b1;
                    segment.Array[start + 2] = b2;
                    segment.Array[start + 3] = b3;
                    break;

                case DataFormat.BADC:
                    segment.Array[start] = b1;
                    segment.Array[start + 1] = b0;
                    segment.Array[start + 2] = b3;
                    segment.Array[start + 3] = b2;
                    break;

                case DataFormat.CDAB:
                    segment.Array[start] = b2;
                    segment.Array[start + 1] = b3;
                    segment.Array[start + 2] = b0;
                    segment.Array[start + 3] = b1;
                    break;

                default: // DCBA
                    segment.Array[start] = b3;
                    segment.Array[start + 1] = b2;
                    segment.Array[start + 2] = b1;
                    segment.Array[start + 3] = b0;
                    break;
            }
        }

        public static void WriteIntToByteArray(ArraySegment<byte> segment, int byteOffset, int value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUIntToByteArray(segment, byteOffset, unchecked((uint)value), dataFormat);
        }

        /// <summary>
        /// 获取long类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static long GetLongFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            return unchecked((long)GetULongFromByteArray(segment, byteOffset, dataFormat));
        }
        /// <summary>
        /// 获取Ulong类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static ulong GetULongFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 8))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;
            byte b0 = segment.Array[start];
            byte b1 = segment.Array[start + 1];
            byte b2 = segment.Array[start + 2];
            byte b3 = segment.Array[start + 3];
            byte b4 = segment.Array[start + 4];
            byte b5 = segment.Array[start + 5];
            byte b6 = segment.Array[start + 6];
            byte b7 = segment.Array[start + 7];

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


        public static void WriteULongToByteArray(ArraySegment<byte> segment, int byteOffset, ulong value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (CheckDataAndOffset(segment, byteOffset, 8))
            {
                throw new ArgumentException("字节数组或字节偏移量无效");
            }

            int start = segment.Offset + byteOffset;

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
                    segment.Array[start] = b0;
                    segment.Array[start + 1] = b1;
                    segment.Array[start + 2] = b2;
                    segment.Array[start + 3] = b3;
                    segment.Array[start + 4] = b4;
                    segment.Array[start + 5] = b5;
                    segment.Array[start + 6] = b6;
                    segment.Array[start + 7] = b7;
                    break;
                case DataFormat.BADC:
                    segment.Array[start] = b1;
                    segment.Array[start + 1] = b0;
                    segment.Array[start + 2] = b3;
                    segment.Array[start + 3] = b2;
                    segment.Array[start + 4] = b5;
                    segment.Array[start + 5] = b4;
                    segment.Array[start + 6] = b7;
                    segment.Array[start + 7] = b6;
                    break;
                case DataFormat.CDAB:
                    segment.Array[start] = b2;
                    segment.Array[start + 1] = b3;
                    segment.Array[start + 2] = b0;
                    segment.Array[start + 3] = b1;
                    segment.Array[start + 4] = b6;
                    segment.Array[start + 5] = b7;
                    segment.Array[start + 6] = b4;
                    segment.Array[start + 7] = b5;
                    break;
                default:
                    segment.Array[start] = b7;
                    segment.Array[start + 1] = b6;
                    segment.Array[start + 2] = b5;
                    segment.Array[start + 3] = b4;
                    segment.Array[start + 4] = b3;
                    segment.Array[start + 5] = b2;
                    segment.Array[start + 6] = b1;
                    segment.Array[start + 7] = b0;
                    break;
            }
        }

        public static void WriteLongToByteArray(ArraySegment<byte> segment, int byteOffset, long value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteULongToByteArray(segment, byteOffset, unchecked((ulong)value), dataFormat);
        }

        /// <summary>
        /// 获取Float类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static unsafe float GetFloatFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            uint bits = GetUIntFromByteArray(segment, byteOffset, dataFormat);

            //不使用 unsafe 时使用
            //return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0)
            return *(float*)&bits;
        }

        public static unsafe void WriteFloatToByteArray(ArraySegment<byte> segment, int byteOffset, float value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteUIntToByteArray(segment, byteOffset, *(uint*)&value, dataFormat);
        }

        /// <summary>
        /// 获取Double类型数据
        /// </summary>
        /// <param name="data">字节数组</param>
        /// <param name="byteOffset">字节偏移量</param>
        /// <param name="dataFormat">字节数据格式（大小端模式）</param>
        public static unsafe double GetDoubleFromByteArray(ArraySegment<byte> segment, int byteOffset, DataFormat dataFormat = DataFormat.ABCD)
        {
            ulong bits = GetULongFromByteArray(segment, byteOffset, dataFormat);

            //不使用 unsafe 时使用
            //return BitConverter.ToDouble(BitConverter.GetBytes(bits), 0)
            return *(double*)&bits;
        }

        public static unsafe void WriteDoubleToByteArray(ArraySegment<byte> segment, int byteOffset, double value, DataFormat dataFormat = DataFormat.ABCD)
        {
            WriteULongToByteArray(segment, byteOffset, *(ulong*)&value, dataFormat);
        }

        private static bool CheckDataAndOffset(ArraySegment<byte> segment, int length, int byteOffset, int bitOffset = 0)
        {
            if (segment.Array == null || byteOffset < 0 || bitOffset < 0 || bitOffset > 7)
            {
                return true;
            }
            if (byteOffset + length > segment.Count)
            {
                return true;
            }
            return false;
        }
    }
}
