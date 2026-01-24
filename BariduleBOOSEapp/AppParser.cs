using BOOSE;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Wrapper around BOOSE.Parser that cleans the script first.
    /// Removes teacher guide lines that start with '*'
    /// Normalises multi-word end tokens (e.g. "end if" and "endif")
    /// </summary>
    public class AppParser
    {
        private readonly IParser _innerParser;

        /// <summary>
        /// Create an AppParser that delegates to the real BOOSE parser.
        /// </summary>
        /// <param name="innerParser">The real BOOSE parser (new Parser(factory, program))</param>
        public AppParser(IParser innerParser)
        {
            _innerParser = innerParser ?? throw new ArgumentNullException(nameof(innerParser));
        }

        /// <summary>
        /// Cleans then parses the whole program.
        /// </summary>
        /// <param name="rawScript">Text from the command box.</param>
        public void ParseProgram(string rawScript)
        {
            string cleaned = Clean(rawScript);
            _innerParser.ParseProgram(cleaned);
        }

        /// <summary>
        /// Removes lines starting with '*' and normalises BOOSE end tokens.
        /// </summary>
        private static string Clean(string rawScript)
        {
            rawScript ??= string.Empty;

            // Remove teacher comment lines (lines that start with '*')
            var lines = rawScript
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                .Where(l => !l.TrimStart().StartsWith("*"));

            string joined = string.Join("\n", lines);

            // Normalise variants BOOSE can be picky about
            // "end if" -> "endif"
            joined = Regex.Replace(joined, @"\bend\s+if\b", "endif", RegexOptions.IgnoreCase);

            // (optional but helpful later)
            joined = Regex.Replace(joined, @"\bend\s+while\b", "endwhile", RegexOptions.IgnoreCase);
            joined = Regex.Replace(joined, @"\bend\s+for\b", "endfor", RegexOptions.IgnoreCase);

            return joined;
        }
    }
}
