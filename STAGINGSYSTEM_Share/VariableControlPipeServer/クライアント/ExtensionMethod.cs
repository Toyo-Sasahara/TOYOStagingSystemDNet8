using System.Windows.Forms;

namespace SasaLib.VariableControlPipeServer
{
    /// <summary>
    /// CheckedListBox の拡張メソッド
    /// </summary>
    public static class ExtensionMethod
    {
        /// <summary>
        /// 全てのチェックボックスを指定値にする
        /// </summary>
        public static void CheckAllCheckBoxes(this CheckedListBox source, bool value)
        {
            for (int i = 0; i < source.Items.Count; i++)
                source.SetItemChecked(i, value);
        }
    }
}
