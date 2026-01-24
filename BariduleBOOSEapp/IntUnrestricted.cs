using BOOSE;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Unrestricted INT variable declaration command.
    /// Allows scripts like: int control = 50
    /// Also supports expressions like: int x = control + 1
    /// </summary>
    public class IntUnrestricted : Command, ICommand
    {
        /// <summary>
        /// Stores the variable name part (example: "control").
        /// </summary>
        private string varName = "";

        /// <summary>
        /// Stores the raw value text (example: "50" or "control + 1").
        /// </summary>
        private string valueText = "0";

        /// <summary>
        /// BOOSE calls this before Compile/Execute to validate the parameters.
        /// If we don't implement it, we get the abstract-member error you're seeing.
        /// </summary>
        /// <param name="parameterList">Parameters passed from the BOOSE parser.</param>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList == null || parameterList.Length < 3)
                throw new CommandException("int syntax is: int name = value");

            // Expected at least: name = value
            if (parameterList[1] != "=")
                throw new CommandException("int syntax is: int name = value");

            if (string.IsNullOrWhiteSpace(parameterList[0]))
                throw new CommandException("int variable name cannot be empty.");
        }

        /// <summary>
        /// Compile runs after parsing (but before execution).
        /// Here I extract the variable name and the value/expression.
        /// </summary>
        public override void Compile()
        {
            // BOOSE gives parameters like: [name, "=", value, ...]
            varName = Parameters[0];

            // Value may be more than one token if it's an expression (e.g. control + 1)
            valueText = string.Join(" ", Parameters, 2, Parameters.Length - 2);
        }

        /// <summary>
        /// Execute runs when the program is running.
        /// Converts the value into an int and stores it in AppStoredProgram.
        /// </summary>
        public override void Execute()
        {
            if (Program is not AppStoredProgram program)
                throw new CommandException("IntUnrestricted requires AppStoredProgram.");

            int value;

            if (program.IsExpression(valueText))
                value = Convert.ToInt32(program.EvaluateExpression(valueText));
            else
                value = Convert.ToInt32(valueText);

            program.SetVar(varName, value);
        }
    }
}
