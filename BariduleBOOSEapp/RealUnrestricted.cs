using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command handles real (double) variable declarations and assignments.
    /// I allow both default declaration and assigning values or expressions.
    /// </summary>
    public class RealUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the name of the variable.
        /// </summary>
        private string _varName = "";

        /// <summary>
        /// Stores the value or expression assigned to the variable.
        /// </summary>
        private string _valueText = "0";

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the real command.
        /// I extract the variable name and determine if a value or expression is provided.
        /// </summary>
        public override void Compile()
        {
            // I trim the parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // I check if there is an equals sign to separate name and value
            int eqIndex = raw.IndexOf('=');

            if (eqIndex < 0)
            {
                // If there is no '=', I treat it as a declaration only
                // and assign a default value of 0
                _varName = raw.Trim();
                _valueText = "0";
            }
            else
            {
                // Otherwise I split the input into variable name and value/expression
                _varName = raw.Substring(0, eqIndex).Trim();
                _valueText = raw.Substring(eqIndex + 1).Trim();
            }

            // I make sure the variable name is not empty
            if (string.IsNullOrWhiteSpace(_varName))
                throw new CommandException("real variable name cannot be empty.");
        }

        /// <summary>
        /// This method executes the real assignment.
        /// I evaluate the value or expression and store it as a double.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("RealUnrestricted requires AppStoredProgram.");

            // I resolve the value as a double
            double value = prog.ResolveDouble(_valueText);

            // Then I store the result in the variable store
            prog.SetVar(_varName, value);
        }
    }
}