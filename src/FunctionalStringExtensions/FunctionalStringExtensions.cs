using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace FunctionalStringExtensions;

/// <summary>
/// Null-safe extension methods for <see cref="string"/>.
/// </summary>
public static class FunctionalStringExtensions
{
    private static readonly object Lock = new();
    private static readonly TimeSpan RegexTimeOut = TimeSpan.FromMilliseconds(100);

    /// <summary>Extensions for a string that may be null.</summary>
    /// <param name="value">The source string.</param>
    extension(string? value)
    {
        /// <summary>
        /// Returns the provided default value if the input string is null or empty.
        /// </summary>
        /// <param name="default">The value to use when the string is null or empty.</param>
        /// <returns>The string itself, or the default value.</returns>
        public string OrDefault(string @default) =>
            string.IsNullOrEmpty(value) ? @default : value;

        /// <summary>
        /// Similar to the <c>OrDefault</c> method, this asynchronous extension returns a default value obtained from a <see cref="Task{TResult}"/> if the input string is null or empty.
        /// </summary>
        /// <param name="default">The value to use when the string is null or empty.</param>
        /// <returns>The string itself, or the default value.</returns>
        public async Task<string> OrDefaultAsync(Task<string> @default) =>
            string.IsNullOrEmpty(value) ? await @default : value;

        /// <summary>
        /// Returns the result of the provided delegate function if the input string is null or empty.
        /// </summary>
        /// <param name="fnDefault">Func to be executed when value is Null or Empty</param>
        /// <returns>Either your string or the result of the Func</returns>
        public string WhenNullOrEmpty(Func<string> fnDefault) =>
            string.IsNullOrEmpty(value) ? fnDefault() : value;

        /// <summary>
        /// Similar to the <c>WhenNullOrEmpty</c> method, this asynchronous extension returns a value obtained from a <see cref="Task{TResult}"/> returned by the delegate function if the input string is null or empty.
        /// </summary>
        /// <param name="fnDefault">Func to be executed when value is Null or Empty</param>
        /// <returns>Either your string or the result of the async Func</returns>
        public async Task<string> WhenNullOrEmptyAsync(Func<Task<string>> fnDefault) =>
            string.IsNullOrEmpty(value) ? await fnDefault() : value;

        /// <summary>
        /// Executes the provided action if the input string is null or empty.
        /// </summary>
        /// <param name="action">Action to be executed when value is Null or Empty</param>
        public void OnNullOrEmpty(Action action)
        {
            if (string.IsNullOrEmpty(value))
            {
                action();
            }
        }

        /// <summary>
        /// Similar to the <c>OnNullOrEmpty</c> method, this asynchronous extension awaits the provided task if the input string is null or empty.
        /// The task has usually started before this call, so its work runs even when the string has a value. Only the awaiting is conditional.
        /// </summary>
        /// <param name="action">Task to be awaited when value is Null or Empty</param>
        public async Task OnNullOrEmptyAsync(Task action)
        {
            if (string.IsNullOrEmpty(value))
            {
                await action;
            }
        }

        /// <summary>
        /// Turns the string into a lowercase slug, with words separated by underscores.
        /// Characters outside ASCII letters, digits and underscore act as word separators, so accented letters are not transliterated.
        /// </summary>
        /// <exception cref="RegexMatchTimeoutException">The string is too long to be processed within 100 milliseconds.</exception>
        /// <returns>The slug, or an empty string if the source is null or empty.</returns>
        public string ToSlug()
        {
            lock (Lock)
            {
                if (string.IsNullOrEmpty(value))
                {
                    return string.Empty;
                }

                var bytes = Encoding.GetEncoding("UTF-8").GetBytes(value);

                var firstReplace = Regex.Replace(Encoding.ASCII.GetString(bytes), @"\s{2,}|[^\w]", " ",
                    RegexOptions.ECMAScript, RegexTimeOut).Trim();

                return Regex.Replace(firstReplace, @"\s+", "_", RegexOptions.None, RegexTimeOut).ToLowerInvariant();
            }
        }

        /// <summary>
        /// Parses the string to an enum value. The comparison is case-sensitive.
        /// </summary>
        /// <param name="default">The value to return when the string does not match</param>
        /// <typeparam name="T">Type of your Enum</typeparam>
        /// <returns>The Enum value parsed or default when not matched</returns>
        public T ToEnum<T>(T @default = default) where T : struct =>
            Enum.TryParse<T>(value, out var result) ? result : @default;

        /// <summary>
        /// Keeps only the letters of the string, including letters outside A to Z (see <see cref="char.IsLetter(char)"/>).
        /// </summary>
        /// <returns>The letters present in the string provided</returns>
        public string OnlyLetters()
        {
            return value.FilterCharacters(char.IsLetter);
        }

        /// <summary>
        /// Keeps only the digits of the string (see <see cref="char.IsDigit(char)"/>).
        /// </summary>
        /// <returns>The numbers present in the string provided</returns>
        public string OnlyNumbers()
        {
            return value.FilterCharacters(char.IsDigit);
        }

        /// <summary>
        /// Keeps only the letters and digits of the string (see <see cref="char.IsLetterOrDigit(char)"/>).
        /// </summary>
        /// <returns>The characters and numbers present in the string provided</returns>
        public string OnlyCharactersAndNumbers()
        {
            return value.FilterCharacters(char.IsLetterOrDigit);
        }

        /// <summary>
        /// Keeps only the characters that are neither letters nor digits, including white space.
        /// </summary>
        /// <returns>The special characters present in the string provided</returns>
        public string OnlySpecialCharacters()
        {
            return value.FilterCharacters(c => !char.IsLetterOrDigit(c));
        }

        /// <summary>
        /// Parses the part of the string after the first <c>?</c> into a dictionary of key-value pairs.
        /// </summary>
        /// <param name="autoConvertType">Indicates whether to automatically convert the query values to their appropriate types (e.g., int, bool, double). Default is false.</param>
        /// <returns>
        /// A dictionary containing the parsed query parameters as key-value pairs. The keys are strings, and the values are objects.
        /// If the input string is null or empty, or has no <c>?</c>, an empty dictionary is returned.
        /// </returns>
        /// <exception cref="ArgumentException">The same key appears more than once.</exception>
        public IDictionary<string, object> ParseQueryString(bool autoConvertType = false)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new Dictionary<string, object>();
            }

            var index = value.IndexOf('?');
            if (index < 0 || index >= value.Length)
            {
                return new Dictionary<string, object>();
            }

            var startIndex = index + 1;

            var query = value.AsSpan(startIndex);

            return query.ToString()
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split('=', 2))
                .ToDictionary(
                    part => HttpUtility.UrlDecode(part[0]),
                    part =>
                    {
                        var partValue = MaybeGetValue(part);
                        var decodedValue = HttpUtility.UrlDecode(partValue);
                        return autoConvertType ? ConvertToType(decodedValue) : decodedValue;
                    });

            static string MaybeGetValue(string[] partValue)
            {
                return partValue.Length < 2 ? string.Empty : partValue[1];
            }

            static object ConvertToType(string valueToConvert)
            {
                if (int.TryParse(valueToConvert, NumberStyles.Integer, CultureInfo.InvariantCulture, out var intValue))
                {
                    return intValue;
                }

                if (bool.TryParse(valueToConvert, out var boolValue))
                {
                    return boolValue;
                }

                if (double.TryParse(valueToConvert, NumberStyles.Float | NumberStyles.AllowThousands,
                        CultureInfo.InvariantCulture, out var doubleValue))
                {
                    return doubleValue;
                }

                return valueToConvert;
            }
        }

        private string FilterCharacters(Func<char, bool> predicate)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var chars = value.ToCharArray();
            var sb = new StringBuilder(chars.Length);

            foreach (var c in chars.Where(predicate))
            {
                sb.Append(c);
            }

            return sb.ToString();
        }
    }
}
