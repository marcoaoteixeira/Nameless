using Nameless.Contracts;
using System.Buffers;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Nameless;

/// <summary>
///     Extension methods for <see cref="string" />.
/// </summary>
public static class StringExtensions {
    private static readonly SearchValues<char> AllowedAlphanumeric = SearchValues.Create("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

    /// <param name="self">
    ///     The current <see cref="string" />.
    /// </param>
    extension(string self) {
        /// <summary>
        ///     Remove diacritics from <paramref name="self" /> <see cref="string" />.
        ///     Diacritics are signs, such as an accent or cedilla, which when written
        ///     above or below a letter indicates a difference in pronunciation from
        ///     the same letter when unmarked or differently marked.
        /// </summary>
        /// <returns>
        ///     A new <see cref="string" /> without diacritics.
        /// </returns>
        public string RemoveDiacritics() {
            var normalized = self.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var @char in normalized) {
                if (CharUnicodeInfo.GetUnicodeCategory(@char) != UnicodeCategory.NonSpacingMark) {
                    stringBuilder.Append(@char);
                }
            }

            return stringBuilder.ToString()
                                .Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        ///     Repeats the <paramref name="self" /> N times.
        /// </summary>
        /// <param name="times">Times to repeat.</param>
        /// <returns>A new <see cref="string" /> representing the <paramref name="self" /> repeated N times.</returns>
        public string Repeat(int times) {
            if (times <= 0) { return self; }

            var builder = new StringBuilder();
            for (var counter = 0; counter < times; counter++) {
                builder.Append(self);
            }

            return builder.ToString();
        }

        /// <summary>
        ///     Transforms the <see cref="string" /> instance into a stream.
        /// </summary>
        /// <param name="encoding">The encoding. Default is <see cref="Encoding.UTF8" /> without BOM</param>
        /// <returns>An instance of <see cref="MemoryStream" /> representing the current <see cref="string" />.</returns>
        public MemoryStream ToMemoryStream(Encoding? encoding = null) {
            return new MemoryStream((encoding ?? Defaults.Encoding).GetBytes(self));
        }

        /// <summary>
        ///     Separates a phrase by camel case.
        /// </summary>
        /// <returns>A camel case separated <see cref="string" /> representing the current <see cref="string" />.</returns>
        public string CamelFriendly() {
            var result = new StringBuilder(self);

            for (var idx = self.Length - 1; idx > 0; idx--) {
                var current = result[idx];
                if (current is >= 'A' and <= 'Z') {
                    result.Insert(idx, value: ' ');
                }
            }

            return result.ToString();
        }

        /// <summary>
        ///     Slice the current <see cref="string" /> by <paramref name="characterCount" /> and adds
        ///     an ellipsis defined symbol at the end.
        /// </summary>
        /// <param name="characterCount">The number of characters to slice.</param>
        /// <param name="ellipsis">The ellipsis symbol.</param>
        /// <param name="wordBoundary">Use word boundary to slice.</param>
        /// <returns>A <see cref="string" /> representation of the sliced <see cref="string" />.</returns>
        public string Ellipsize(int characterCount, string ellipsis = "&#160;&#8230;", bool wordBoundary = false) {
            if (characterCount < 0 || self.Length <= characterCount) {
                return self;
            }

            // search beginning of word
            var backup = characterCount;
            while (characterCount > 0 && self[characterCount - 1].IsLetter()) {
                characterCount--;
            }

            // search previous word
            while (characterCount > 0 && self[characterCount - 1].IsWhiteSpace()) {
                characterCount--;
            }

            // if it was the last word, recover it, unless boundary is requested
            if (characterCount == 0 && !wordBoundary) {
                characterCount = backup;
            }

            var trimmed = self[..characterCount];

            return string.Concat(trimmed, ellipsis);
        }

        /// <summary>
        ///     Transforms a hex <see cref="string" /> value into a <see cref="byte" /> array.
        /// </summary>
        /// <returns>An array of <see cref="byte" />.</returns>
        public byte[] ToHexByteArray() {
            var result = Enumerable.Range(start: 0, self.Length)
                                   .Where(index => index % 2 == 0)
                                   .Select(index => Convert.ToByte(self.Substring(index, length: 2),
                                       fromBase: 16 /* hexadecimal */));

            return [.. result];
        }

        /// <summary>
        ///     Replaces all occurrences from <paramref name="self" /> with the values presents
        ///     in <paramref name="replacements" />.
        /// </summary>
        /// <param name="replacements">The replacements.</param>
        /// <returns>A replaced <see cref="string" />.</returns>
        public string ReplaceAll(IDictionary<string, string> replacements) {
            var pattern = $"{string.Join(separator: "|", replacements.Keys)}";

            return Regex.Replace(self, pattern, match => replacements[match.Value]);
        }

        /// <summary>
        ///     Converts the <paramref name="self" /> into a Base64 <see cref="string" /> representation.
        /// </summary>
        /// <param name="encoding">The encoding. Default is <see cref="Encoding.UTF8" /> without BOM</param>
        /// <returns>The Base64 <see cref="string" /> representation.</returns>
        public string ToBase64(Encoding? encoding = null) {
            return Convert.ToBase64String((encoding ?? Defaults.Encoding).GetBytes(self));
        }

        /// <summary>
        ///     Converts from a Base64 <see cref="string" /> representation.
        /// </summary>
        /// <param name="encoding">The encoding. Default is <see cref="Encoding.UTF8" /> without BOM</param>
        /// <returns>The <see cref="string" /> representation.</returns>
        public string FromBase64(Encoding? encoding = null) {
            return (encoding ?? Defaults.Encoding).GetString(Convert.FromBase64String(self));
        }

        /// <summary>
        ///     Strips a <see cref="string" /> by the specified <see cref="char" /> from <paramref name="chars" />.
        /// </summary>
        /// <param name="chars">Stripper values</param>
        /// <returns>A stripped version of the <paramref name="self" /> parameter.</returns>
        public string Strip(params char[] chars) {
            var result = new char[self.Length];
            var cursor = 0;

            var toStrip = self.Where(current => Array.IndexOf(chars, current) < 0);
            foreach (var current in toStrip) {
                result[cursor++] = current;
            }

            return new string(result, startIndex: 0, cursor);
        }

        /// <summary>
        ///     Strips a <see cref="string" /> by the specified function.
        /// </summary>
        /// <param name="predicate">The stripper function.</param>
        /// <returns>A stripped version of the <paramref name="self" /> parameter.</returns>
        public string Strip(Func<char, bool> predicate) {
            var result = new char[self.Length];
            var cursor = 0;

            foreach (var current in self.Where(current => !predicate(current))) {
                result[cursor++] = current;
            }

            return new string(result, startIndex: 0, cursor);
        }

        /// <summary>
        ///     Checks if there is any presence of the specified <see cref="char" />s in the self <see cref="string" />.
        /// </summary>
        /// <param name="chars">The <see cref="char" />s to check.</param>
        /// <returns><see langword="true"/> if any of the <see cref="char" /> exists, otherwise, <see langword="false"/>.</returns>
        public bool Any(params char[] chars) {
            return chars.Length != 0 && self.Any(current => Array.IndexOf(chars, current) >= 0);
        }

        /// <summary>
        ///     Checks if there is all presences of the specified <see cref="char" />s in the self <see cref="string" />.
        /// </summary>
        /// <param name="chars">The <see cref="char" />s to check.</param>
        /// <returns><see langword="true"/> if all of the <see cref="char" /> exists, otherwise, <see langword="false"/>.</returns>
        public bool All(params char[] chars) {
            return self.All(current => Array.IndexOf(chars, current) >= 0);
        }

        /// <summary>
        ///     Generates a valid technical name.
        /// </summary>
        /// <param name="maxSize">The maximum size of the name.</param>
        /// <remarks>Uses a white list set of chars.</remarks>
        /// <returns>The "safe" version of the current string.</returns>
        public string ToTechnicalName(int maxSize = 128) {
            var result = self.RemoveDiacritics();

            if (string.IsNullOrWhiteSpace(result)) { return string.Empty; }

            result = result.Strip(character => !character.IsLetter() && !char.IsDigit(character));

            if (string.IsNullOrWhiteSpace(result)) { return string.Empty; }

            result = result.Trim();

            // don't allow non A-Z chars as first letter, as they are not allowed in prefixes
            while (result.Length > 0 && !result[index: 0].IsLetter()) {
                result = result[1..];
            }

            if (result.Length > maxSize) {
                result = result[..maxSize];
            }

            return result;
        }

        /// <summary>
        ///     Removes all HTML tags from <paramref name="self" /> <see cref="string" />.
        /// </summary>
        /// <param name="htmlDecode"><see langword="true"/> if should HTML decode.</param>
        /// <returns>The <see cref="string" /> without HTML tags</returns>
        public string RemoveHtmlTags(bool htmlDecode = false) {
            var content = new char[self.Length];

            var cursor = 0;
            var inside = false;
            foreach (var current in self) {
                switch (current) {
                    case '<':
                        inside = true;
                        continue;

                    case '>':
                        inside = false;
                        continue;
                }

                if (!inside) {
                    content[cursor++] = current;
                }
            }

            var result = new string(content, startIndex: 0, cursor);
            return htmlDecode ? WebUtility.HtmlDecode(result) : result;
        }

        /// <summary>
        ///     Checks if the <paramref name="self" /> <see cref="string" /> contains the specified value.
        /// </summary>
        /// <param name="contains">The text that should look for.</param>
        /// <param name="stringComparison">Comparison style.</param>
        /// <returns><see langword="true"/> if contains, otherwise, <see langword="false"/>.</returns>
        public bool Contains(string contains, StringComparison stringComparison = StringComparison.CurrentCultureIgnoreCase) {
            return self.IndexOf(contains, stringComparison) > 0;
        }

        /// <summary>
        ///     Checks if the <paramref name="self" /> matches (Regexp) a specified pattern.
        /// </summary>
        /// <param name="regExp">The regexp.</param>
        /// <param name="regexOptions">The regexp options.</param>
        /// <returns><see langword="true"/> if matches, otherwise, <see langword="false"/>.</returns>
        public bool IsMatch(string regExp, RegexOptions regexOptions = RegexOptions.None) {
            return Regex.IsMatch(self, regExp, regexOptions);
        }

        /// <summary>
        ///     Replaces a specified value given a regexp.
        /// </summary>
        /// <param name="regExp">The regexp.</param>
        /// <param name="replacement">The replacement value..</param>
        /// <param name="regexOptions">The regexp options</param>
        /// <returns>A <see cref="string" /> representing the new value.</returns>
        public string Replace(string regExp, string replacement, RegexOptions regexOptions = RegexOptions.None) {
            return Regex.Replace(self, regExp, replacement, regexOptions);
        }

        /// <summary>
        ///     Splits the <paramref name="self" /> <see cref="string" /> by the specified regexp.
        /// </summary>
        /// <param name="regExp">The regexp.</param>
        /// <param name="regexOptions">The regexp options.</param>
        /// <returns>An array of <see cref="string" />.</returns>
        public string[] Split(string regExp, RegexOptions regexOptions = RegexOptions.None) {
            return Regex.Split(self, regExp, regexOptions);
        }

        /// <summary>
        ///     Returns a <see cref="byte" /> array representation of the <paramref name="self" /> <see cref="string" />.
        /// </summary>
        /// <param name="encoding">The encoding. Default is <see cref="Encoding.UTF8" /> without BOM</param>
        /// <returns>An array of <see cref="byte" />.</returns>
        public byte[] GetBytes(Encoding? encoding = null) {
            return (encoding ?? Defaults.Encoding).GetBytes(self);
        }

        /// <summary>
        ///     Splits the <paramref name="self" /> by camel case.
        /// </summary>
        /// <returns>An array of <see cref="string" />.</returns>
        /// <remarks>Source: http://haacked.com/archive/2005/09/24/splitting-pascalcamel-cased-strings.aspx </remarks>
        public string[] SplitUpperCase() {
            var words = new StringCollection();
            var wordStartIndex = 0;
            var letters = self.ToCharArray();
            var previousChar = char.MinValue;

            // Skip the first letter. we don't care what case it is.
            for (var idx = 1; idx < letters.Length; idx++) {
                if (letters[idx].IsUpper() && !previousChar.IsWhiteSpace()) {
                    //Grab everything before the current character.
                    words.Add(new string(letters, wordStartIndex, idx - wordStartIndex));
                    wordStartIndex = idx;
                }

                previousChar = letters[idx];
            }

            //We need to have the last word.
            words.Add(new string(letters, wordStartIndex, letters.Length - wordStartIndex));
            var wordArray = new string[words.Count];
            words.CopyTo(wordArray, index: 0);

            return wordArray;
        }

        /// <summary>
        ///     Retrieves the MD5 for the current string.
        /// </summary>
        /// <param name="encoding">The encoding.</param>
        /// <returns>The MD5 representation for the <paramref name="self" />.</returns>
        public string GetMD5(Encoding? encoding = null) {
            var buffer = (encoding ?? Defaults.Encoding).GetBytes(self);
            var result = MD5.HashData(buffer);

            return BitConverter.ToString(result);
        }
    }

    /// <param name="self">The current <see cref="string" /></param>
    extension(string? self) {
        /// <summary>
        ///     Returns a substring value from the current <see cref="string" /> in a safe manner.
        /// </summary>
        /// <param name="start">The start value.</param>
        /// <param name="length">The length value.</param>
        /// <returns>A <see cref="string" /> representing the substring value.</returns>
        public string SafeSubstring(int start, int length) {
            if (self is null || start < 0 || length <= 0 || self.Length <= start) {
                return string.Empty;
            }

            if (self.Length < start + length) {
                length = self.Length - start;
            }

            return self.Length > length ? self.Substring(start, length) : self;
        }

        /// <summary>
        ///     Converts the string value into a boolean value.
        /// </summary>
        /// <returns>
        ///     <see langword="true"/> if the string value represents a boolean
        ///     value <c>true</c>; otherwise, <see langword="false"/>.
        /// </returns>
        public bool ToBoolean() {
            const string TrueAsYes = "Yes";
            const string TrueAsY = "Y";
            const string FalseAsNo = "No";
            const string FalseAsN = "N";

            // we'll consider null as false.
            if (self is null) { return false; }

            // any numeric value greater than 0 is true.
            if (double.TryParse(self, out var result)) {
                return result > 0d;
            }

            // check if is YES or Y
            if (string.Equals(self, TrueAsYes, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(self, TrueAsY, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }

            // check if is NO or N
            if (string.Equals(self, FalseAsNo, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(self, FalseAsN, StringComparison.OrdinalIgnoreCase)) {
                return false;
            }

            // self-explanatory.
            return string.Equals(self, bool.TrueString, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <param name="self">The current instance of <see cref="string" />.</param>
    extension(string self) {
        /// <summary>
        ///     Removes, from the start of the current string, the first occurence of
        ///     any value of <paramref name="values" />.
        /// </summary>
        /// <param name="values">A collection of values to match.</param>
        /// <param name="comparison">The comparison type.</param>
        /// <returns>The current <see cref="string" /> without the matching start, if exists.</returns>
        public string RemoveHead(string[] values, StringComparison comparison = StringComparison.OrdinalIgnoreCase) {
            foreach (var value in values) {
                if (string.IsNullOrWhiteSpace(value)) {
                    continue;
                }

                if (self.StartsWith(value, comparison)) {
                    return self[value.Length..];
                }
            }

            return self;
        }

        /// <summary>
        ///     Removes, from the end of the current string, the first occurence of
        ///     any value of <paramref name="values" />.
        /// </summary>
        /// <param name="values">A collection of values to match.</param>
        /// <param name="comparison">The comparison type.</param>
        /// <returns>The current <see cref="string" /> without the matching end, if exists.</returns>
        public string RemoveTail(string[] values, StringComparison comparison = StringComparison.Ordinal) {
            foreach (var value in values) {
                if (string.IsNullOrWhiteSpace(value)) {
                    continue;
                }

                if (self.EndsWith(value, comparison)) {
                    return self[..^value.Length];
                }
            }

            return self;
        }
    }

    /// <param name="self">The current string.</param>
    extension(string? self) {
        /// <summary>
        ///     If the current <see cref="string" /> is <see langword="null"/> or <see cref="string.Empty" /> or
        ///     only white spaces, it will return the <paramref name="fallback" />.
        /// </summary>
        /// <param name="fallback">The fallback.</param>
        /// <returns>
        ///     if <see cref="string" /> is <see langword="null"/> or <see cref="string.Empty" />,
        ///     it will return the <paramref name="fallback" />, otherwise; the current
        ///     string.
        /// </returns>
        public string WithFallback(string fallback) {
            return string.IsNullOrWhiteSpace(self) ? fallback : self;
        }

        /// <summary>
        ///     Converts the current <see cref="string" /> to snake_case format.
        /// </summary>
        /// <param name="separator">
        ///     The character used as the separator. Default is '_'.
        /// </param>
        /// <returns>
        ///     A <see cref="string" /> in snake_case format. If the input is
        ///     <see langword="null" />, returns an empty string.
        /// </returns>
        /// <remarks>
        ///     This method inserts the specified separator before uppercase letters
        ///     that are not at the start or end of the string, and converts all
        ///     characters to lowercase.
        /// </remarks>
        public string ToSnakeCase(char separator = '_') {
            if (self is null) { return string.Empty; }

            return string
                   .Concat(
                       self.Select((@char, index) => index > 0 &&
                                                     index < self.Length - 1 &&
                                                     char.IsUpper(@char) &&
                                                     self[index - 1] != separator &&
                                                     !char.IsUpper(self[index - 1])
                           ? $"{separator}{@char}"
                           : @char.ToString()
                       ))
                   .ToLower();
        }

        /// <summary>
        ///     Returns only the ASCII letters and digits of the current string value.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        ///     The current string value is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     The current string value is empty, whitespace, or has no ASCII
        ///     alphanumeric characters.
        /// </exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ToAlphanumeric() {
            Throws.When.NullOrWhiteSpace(self);

            ReadOnlySpan<char> source = self;

            var firstInvalid = source.IndexOfAnyExcept(AllowedAlphanumeric);
            if (firstInvalid < 0) {
                return self; // already clean: no allocation
            }

            char[]? rented = null;
            var buffer = source.Length <= 256
                ? stackalloc char[256]
                : rented = ArrayPool<char>.Shared.Rent(source.Length);

            try {
                source[..firstInvalid].CopyTo(buffer);
                var written = firstInvalid;

                foreach (var c in source[(firstInvalid + 1)..]) {
                    if (char.IsAsciiLetterOrDigit(c)) {
                        buffer[written++] = c;
                    }
                }

                return written == 0 ?
                    throw new ArgumentException(
                        message: "Value contains no alphanumeric characters.",
                        paramName: nameof(self)
                    )
                    : new string(buffer[..written]);
            }
            finally {
                if (rented is not null) {
                    ArrayPool<char>.Shared.Return(rented);
                }
            }
        }
    }
}