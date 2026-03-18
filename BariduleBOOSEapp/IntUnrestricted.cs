using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares or updates an integer variable in a BOOSE script.
    ///
    /// Syntax:
    ///   int name = value
    ///   int name = expression
    ///   int name = otherVariable
    ///
    /// Examples:
    ///   int count = 0
    ///   int count = count + 1
    ///   int x = y
    /// </summary>
    public class IntUnrestricted : Command, IAppCommand
    {
        private string _varName   = "";
        private string _valueText = "0";

        /// <summary>No strict validation — errors are caught in Execute.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// Parses the variable name and value from ParameterList (the raw string).
        /// Format expected: "name = value"
        /// </summary>
        public override void Compile()
        {
            // ParameterList is the raw string after the keyword e.g. "count = 5"
            string raw = ParameterList?.Trim() ?? "";

            int eqIndex = raw.IndexOf('=');
            if (eqIndex < 0)
                throw new CommandException("int syntax:  int name = value");

            _varName   = raw.Substring(0, eqIndex).Trim();
            _valueText = raw.Substring(eqIndex + 1).Trim();

            if (string.IsNullOrWhiteSpace(_varName))
                throw new CommandException("int variable name cannot be empty.");
            if (string.IsNullOrWhiteSpace(_valueText))
                throw new CommandException("int value cannot be empty.");
        }

        /// <summary>
        /// Resolves the value at runtime (literal, variable name, or expression)
        /// and stores the result as an int inside AppStoredProgram.
        /// </summary>
        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("IntUnrestricted requires AppStoredProgram.");

            int value = prog.ResolveInt(_valueText);
            prog.SetVar(_varName, value);
        }
    }
}
