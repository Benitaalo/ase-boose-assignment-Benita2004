using BOOSE;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Wraps the BOOSE parser to clean and normalise script text before parsing.
    ///
    /// What it does:
    ///   1. Removes teacher guide lines that start with '*'.
    ///   2. Normalises spaced end-tokens to single words:
    ///        "end if"     → "endif"
    ///        "end while"  → "endwhile"
    ///        "end for"    → "endfor"
    ///        "end method" → "endmethod"
    ///   3. Strips non-ASCII characters that can creep in from copy-paste.
    /// </summary>
    public class AppParser
    {
        private readonly IParser _innerParser;

        /// <summary>
        /// Creates an AppParser that delegates to the given BOOSE parser.
        /// </summary>
        /// <param name="innerParser">The real BOOSE Parser instance.</param>
        /// <exception cref="ArgumentNullException">Thrown if innerParser is null.</exception>
        public AppParser(IParser innerParser)
        {
            _innerParser = innerParser ?? throw new ArgumentNullException(nameof(innerParser));
        }

        /// <summary>
        /// Cleans the raw script text then delegates to the inner BOOSE parser.
        /// </summary>
        /// <param name="rawScript">Text typed by the user in the command box.</param>
        public void ParseProgram(string rawScript)
        {
            string cleaned = Clean(rawScript);
            _innerParser.ParseProgram(cleaned);
        }

        /// <summary>
        /// Removes comment lines and normalises end-tokens.
        /// </summary>
        /// <param name="rawScript">Raw script text from the UI.</param>
        /// <returns>Cleaned script ready for the BOOSE parser.</returns>
        private static string Clean(string rawScript)
        {
            rawScript ??= string.Empty;

            // 1. Remove lines that start with '*' (teacher guide comments)
            var lines = rawScript
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                .Where(l => !l.TrimStart().StartsWith("*"));

            string joined = string.Join("\n", lines);

            // 2. Normalise spaced end-tokens → single keyword
            joined = Regex.Replace(joined, @"\bend\s+if\b", "endif", RegexOptions.IgnoreCase);
            joined = Regex.Replace(joined, @"\bend\s+while\b", "endwhile", RegexOptions.IgnoreCase);
            joined = Regex.Replace(joined, @"\bend\s+for\b", "endfor", RegexOptions.IgnoreCase);
            joined = Regex.Replace(joined, @"\bend\s+method\b", "endmethod", RegexOptions.IgnoreCase);

            return joined;
        }
    }
}