using System.Linq;
namespace BasicCSharpExtensions
{
    /// <summary>
    /// Provides extension methods for arrays.
    /// </summary>
    public static class ArrayExtensions
    {
        public static string ToCommaSeparatedString<T>(this T[] arr)
        {
            return string.Join(",", arr);
        }
    }

}

