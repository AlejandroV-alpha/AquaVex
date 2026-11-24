using System;
using TMPro;

namespace AquaVex.UI.Frontend
{
    /// <summary>Keeps overlong pastes from replacing a name with a truncated value.</summary>
    public sealed class PlayerNameInputField : TMP_InputField
    {
        public event Action PasteTooLong;

        /// <summary>Checks the complete paste before TMPro edits the selection.</summary>
        protected override void Append(string input)
        {
            int selectedLength = Math.Abs(selectionStringAnchorPosition - selectionStringFocusPosition);
            if (characterLimit > 0 && text.Length - selectedLength + input.Length > characterLimit)
            {
                if (PasteTooLong != null)
                {
                    PasteTooLong.Invoke();
                }
                return;
            }

            base.Append(input);
        }
    }
}
