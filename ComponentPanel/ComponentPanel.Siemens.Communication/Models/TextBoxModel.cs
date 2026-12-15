using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.Siemens.Communication
{
    public class TextBoxModel
    {
        /// <summary>
        /// 同类型位置
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public DataType DataType { get; set; }
        /// <summary>
        /// 字节偏移
        /// </summary>
        public int ByteOffset { get; set; }
        /// <summary>
        /// 位偏移
        /// </summary>
        public int BitOffset { get; set; }
        /// <summary>
        /// 文本框
        /// </summary>
        public TextBox TextBox { get; set; }
    }
}
