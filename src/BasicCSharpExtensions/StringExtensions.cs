namespace BasicCSharpExtensions
{
    /// <summary>
    /// Provides extension methods for the string class.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Capitalizes the first letter of the string.
        /// </summary>
        /// <param name="str">The string to capitalize.</param>
        /// <returns>The string, with the first letter capitalized.</returns>
        public static string CapitalizeFirst(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }
            return char.ToUpper(str[0]) + str.Substring(1);
        }
    }

}

