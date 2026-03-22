using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This class handles boolean variable declarations and updates in my BOOSE program.
    /// It allows assigning true, false, or evaluating an expression that results in a boolean value.
    /// Syntax: bool name = value
    /// </summary>
    public class BoolUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the name of the boolean variable.
        /// </summary>
        private string _varName = "";

        /// <summary>
        /// Stores the value or expression assigned to the variable.
        /// </summary>
        private string _valueText = "false";

        /// <summary>
        /// I leave this empty because I handle parameter parsing myself in Compile().
        /// </summary>
        /// <param name="parameterList">The parameters passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the boolean command.
        /// I split the input at the equals sign to separate the variable name and value.
        /// </summary>
        public override void Compile()
        {
            // I trim the raw parameter text first to avoid issues with spacing
            string raw = ParameterList?.Trim() ?? "";

            // I find the position of the equals sign to split name and value
            int eqIndex = raw.IndexOf('=');

            // If there is no equals sign, the syntax is invalid
            if (eqIndex < 0)
                throw new CommandException("bool syntax:  bool name = value");

            // I extract and store the variable name (left side)
            _varName = raw.Substring(0, eqIndex).Trim();

            // I extract and store the value or expression (right side)
            _valueText = raw.Substring(eqIndex + 1).Trim();
        }

        /// <summary>
        /// This method executes the boolean assignment.
        /// I either parse a literal boolean or evaluate an expression to get the final value.
        /// </summary>
        public override void Execute()
        {
            // I get the current AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("BoolUnrestricted requires AppStoredProgram.");

            bool value;

            // If the value is directly true or false, I parse it immediately
            if (bool.TryParse(_valueText, out bool lit))
                value = lit;
            else
                // Otherwise I evaluate the expression to determine the boolean result
                value = prog.EvaluateCondition(_valueText);

            // Finally I store the result in my variable store
            prog.SetVar(_varName, value);
        }
    }
}