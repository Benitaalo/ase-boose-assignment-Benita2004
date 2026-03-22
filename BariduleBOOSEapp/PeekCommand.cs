using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command reads a value from an array at a specific index
    /// and stores it in a variable.
    /// </summary>
    public class PeekCommand : Command, IAppCommand
    {
        /// <summary>
        /// Stores the variable name that will receive the value.
        /// </summary>
        private string _varName = "";

        /// <summary>
        /// Stores the name of the array being accessed.
        /// </summary>
        private string _arrayName = "";

        /// <summary>
        /// Stores the index value or expression.
        /// </summary>
        private string _indexToken = "0";

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the peek command.
        /// I extract the variable name, array name, and index.
        /// </summary>
        public override void Compile()
        {
            // I trim the parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // I find the equals sign to split left and right sides
            int eqIndex = raw.IndexOf('=');

            // If '=' is missing, the syntax is invalid
            if (eqIndex < 0)
                throw new CommandException("peek syntax:  peek variableName = arrayName index");

            // Left side is the variable name
            _varName = raw.Substring(0, eqIndex).Trim();

            // Right side contains the array name and index
            string rightPart = raw.Substring(eqIndex + 1).Trim();

            // I split the right side into tokens
            string[] rightTokens = rightPart.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            // There must be at least an array name and an index
            if (rightTokens.Length < 2)
                throw new CommandException("peek syntax:  peek variableName = arrayName index");

            // I store the array name and index token
            _arrayName = rightTokens[0];
            _indexToken = rightTokens[1];
        }

        /// <summary>
        /// This method executes the peek command.
        /// I retrieve the value from the array and store it in the variable.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("PeekCommand requires AppStoredProgram.");

            // I check if the array exists
            if (!prog.VariableExists(_arrayName))
                throw new CommandException($"Array '{_arrayName}' does not exist.");

            // I resolve the index value (can be literal, variable, or expression)
            int index = prog.ResolveInt(_indexToken);

            // I retrieve the actual array object
            object arr = GetArray(prog, _arrayName);

            if (arr is int[] intArr)
            {
                // I check bounds before accessing the array
                if (index < 0 || index >= intArr.Length)
                    throw new CommandException($"Index {index} out of bounds for array '{_arrayName}'.");

                prog.SetVar(_varName, intArr[index]);
            }
            else if (arr is double[] dblArr)
            {
                if (index < 0 || index >= dblArr.Length)
                    throw new CommandException($"Index {index} out of bounds for array '{_arrayName}'.");

                prog.SetVar(_varName, dblArr[index]);
            }
            else
            {
                // If it is not a recognised array type, I throw an error
                throw new CommandException($"'{_arrayName}' is not an array.");
            }
        }

        /// <summary>
        /// This helper method retrieves the array from the program's internal storage.
        /// I use reflection here to access the private variable dictionary.
        /// </summary>
        private static object GetArray(AppStoredProgram prog, string name)
        {
            var field = typeof(AppStoredProgram).GetField("_vars",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var dict = field?.GetValue(prog) as System.Collections.Generic.Dictionary<string, object>;

            if (dict != null && dict.TryGetValue(name, out object val))
                return val;

            return null;
        }
    }
}