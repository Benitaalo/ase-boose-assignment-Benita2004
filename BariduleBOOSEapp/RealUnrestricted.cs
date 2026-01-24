using BOOSE;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace BariduleBOOSEapp
{
    /// <summary>
    /// Unrestricted REAL variable declaration command.
    /// Example usage in script:
    /// real speed = 12.5
    /// real x = y + 2.5
    /// </summary>
    public class RealUnrestricted : Command, ICommand
    {
        /// <summary>
        /// Name of the variable being created.
        /// </summary>
        private string varName = "";

        /// <summary>
        /// Text version of the value or expression.
        /// </summary>
        private string valueText = "0";

        /// <summary>
        /// Reads parameters from the parsed command.
        /// Expected format: real name = value
        /// </summary>
        public override void Compile()
        {
            if (Parameters.Length >= 1)
                varName = Parameters[0];

            if (Parameters.Length >= 3 && Parameters[1] == "=")
                valueText = Parameters[2];
        }

        /// <summary>
        /// Executes the command and stores the value in AppStoredProgram.
        /// Supports expressions using existing variables.
        /// </summary>
        public override void Execute()
        {
            AppStoredProgram program = (AppStoredProgram)Program;

            double value;

            if (program.IsExpression(valueText))
                value = Convert.ToDouble(program.EvaluateExpression(valueText));
            else
                value = Convert.ToDouble(valueText);

            program.SetVar(varName, value);
        }

        /// <summary>
        /// BOOSE requires this method for parameter checking.
        /// I allow all parameters and handle errors during execution instead.
        /// </summary>
        /// <param name="parameters">Raw parameters from the parser.</param>
        public override void CheckParameters(string[] parameters)
        {
            // No restriction — allow everything
        }
    }
}
