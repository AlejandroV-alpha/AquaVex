using System;
using TMPro;

namespace AquaVex.UI.Frontend
{
    /// <summary>Rejects pasted room codes that cannot fit in full.</summary>
    public sealed class RoomCodeInputField : TMP_InputField
    {
        /// <summary>Checks the full paste before TextMeshPro inserts individual characters.</summary>
        protected override void Append(string input)
        {
            string pastedCode = input.Trim();
            int selectionLength = Math.Abs(selectionStringAnchorPosition - selectionStringFocusPosition);
            int resultingLength = text.Length - selectionLength + pastedCode.Length;
            if (pastedCode.Length == 0 || resultingLength > characterLimit)
            {
                return;
            }
            foreach (char character in pastedCode)
            {
                if (char.IsControl(character))
                {
                    return;
                }
            }

            base.Append(pastedCode);
        }
    }
}
