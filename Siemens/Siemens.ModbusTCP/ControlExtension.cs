using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Siemens.ModbusTCP
{
    public static class ControlExtension
    {
        public static string GetSelectedText(this ComboBox comboBox)
        {
            return comboBox.SelectedItem?.ToString();
        }

        public static int GetSelectedTextToInt(this ComboBox comboBox)
        {
            string text = GetSelectedText(comboBox);
            if (!string.IsNullOrEmpty(text) && int.TryParse(text, out int result))
                return result;
            return 0;
        }

        public static TEnum GetSelectedTextToEnum<TEnum>(this ComboBox comboBox)
        {
            string text = GetSelectedText(comboBox);
            return (TEnum)Enum.Parse(typeof(TEnum), text);
        }

        public static string GetText(this TextBox textBox)
        {
            return textBox.Text.Trim();
        }

        public static bool GetTextToBool(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && bool.TryParse(text, out bool result))
                return result;
            return false;
        }

        public static byte GetTextToByte(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && byte.TryParse(text, out byte result))
                return result;
            return 0;
        }

        public static short GetTextToShort(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && short.TryParse(text, out short result))
                return result;
            return 0;
        }

        public static ushort GetTextToUShort(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && ushort.TryParse(text, out ushort result))
                return result;
            return 0;
        }

        public static int GetTextToInt(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && int.TryParse(text, out int result))
                return result;
            return 0;
        }

        public static uint GetTextToUInt(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && uint.TryParse(text, out uint result))
                return result;
            return 0;
        }

        public static float GetTextFloat(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && float.TryParse(text, out float result))
                return result;
            return 0;
        }

        public static double GetTextDouble(this TextBox textBox)
        {
            string text = GetText(textBox);
            if (!string.IsNullOrEmpty(text) && double.TryParse(text, out double result))
                return result;
            return 0;
        }
    }
}
