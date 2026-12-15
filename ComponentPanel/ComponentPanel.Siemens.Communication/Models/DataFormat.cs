using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentPanel.Siemens.Communication
{
    /// <summary>
    /// 数据格式（字节顺序，大小端）
    /// </summary>
    public enum DataFormat
    {
        /// <summary>
        /// 顺序排序（大端模式，高字节 → 低字节，西门子 S7 PLC 默认格式）
        /// </summary>
        ABCD,
        /// <summary>
        /// 单字反转（字内字节交换，每 2 字节内部交换，部分设备/Modbus 单字内字节序不同）
        /// </summary>
        BADC,
        /// <summary>
        /// 双字反转（字序交换，每 4 字节内部交换，部分设备/Modbus 双字内字节序不同）
        /// </summary>
        CDAB,
        /// <summary>
        /// 倒序排序（小端模式，低字节 → 高字节，C# / x86 本机小端格式）
        /// </summary>
        DCBA
    }
}
