using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace BariduleBOOSEapp
{
    /// <summary>
    /// Unrestricted BOOL variable declaration command.
    /// Example usage in script:
    /// bool test = control less than 10
    /// bool flag = true
    /// </summary>
    public class BoolUnrestricted : Command, ICommand
    {
        /// <summary>
        /// Name of the variable being created.
        /// </summary>
        private string varName = "";

        /// <summary>
        /// Text version of the value or expression.
        /// </summary>
        private string valueText = "false";

        /// <summary>
        /// Reads the parsed parameters from the script line.
        /// Expected format: bool name = value
        /// </summary>
        public override void Compile()
        {
            if (Parameters.Length >= 1)
                varName = Parameters[0];

            if (Parameters.Length >= 3 && Parameters[1] == "=")
                valueText = Parameters[2];
        }

        /// <summary>
        /// Executes the command and stores the boolean value
        /// in the AppStoredProgram variable dictionary.
        /// Supports expressions like: control less than 10
        /// </summary>
        public override void Execute()
        {
            AppStoredProgram program = (AppStoredProgram)Program;

            bool value;

            if (program.IsExpression(valueText))
                value = Convert.ToBoolean(program.EvaluateExpression(valueText));
            else
                value = Convert.ToBoolean(valueText);

            program.SetVar(varName, value);
        }

        /// <summary>
        /// BOOSE requires this method for parameter checking.
        /// I allow all parameters and handle errors during execution instead.
        /// </summary>
        /// <param name="parameters">Raw parameters from the parser.</param>
        public override void CheckParameters(string[] parameters)
        {
            // No restrictions – handled later in Execute
        }
    }
}
