using System;
using System.Text;
using TMPro;

namespace AquaVex.UI.Frontend
{
    /// <summary>Aligns live control bindings into action and input columns.</summary>
    public sealed class ControlBindingsText : TextMeshProUGUI
    {
        private const string Separator = "   ";
        private const string InputColumn = "<pos=360px>";
        private const string RowHeight = "<line-height=60px>";

        /// <summary>Formats the displayed rows while the presenter supplies their content.</summary>
        public override string text
        {
            get
            {
                return base.text;
            }
            set
            {
                base.text = FormatRows(value);
            }
        }

        /// <summary>Places the first binding of every row at the same horizontal position.</summary>
        private static string FormatRows(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var columns = new StringBuilder(value.Length);
            columns.Append(RowHeight);
            bool first = true;
            foreach (string row in value.Split('\n'))
            {
                if (!first)
                {
                    columns.Append('\n');
                }

                first = false;
                int separatorIndex = row.IndexOf(Separator, StringComparison.Ordinal);
                if (separatorIndex < 0)
                {
                    columns.Append(row);
                    continue;
                }

                columns.Append(row, 0, separatorIndex);
                columns.Append(InputColumn);
                int bindingIndex = separatorIndex + Separator.Length;
                columns.Append(row, bindingIndex, row.Length - bindingIndex);
            }

            return columns.ToString();
        }
    }
}
