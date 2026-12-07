namespace Cubase.Macro.Extensions
{
    public static class StringExtensions
    {
        public static string BoolToYesNo(this bool value)
        {
            return value ? "Yes" : "No";
        }

        public static string BoolToYesNoFlip(this bool value)
        {
            return value ? "No" : "Yes";
        }

        public static bool StringToBoolYesyNo(this string text)
        {
            return text == "Yes" ? true : false;
        }
    }
}
