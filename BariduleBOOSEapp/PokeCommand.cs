using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command sets a value at a specific index in an array.
    /// It supports both integer and real arrays and allows expressions for the value.
    /// </summary>
    public class PokeCommand : Command, IAppCommand
    {
        /// <summary>
        /// Stores the name of the array being modified.
        /// </summary>
        private string _arrayName = "";

        /// <summary>
        /// Stores the index value or expression.
        /// </summary>
        private string _indexToken = "0";

        /// <summary>
        /// Stores the value or expression to be assigned.
        /// </summary>
        private string _valueToken = "0";

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the poke command.
        /// I extract the array name, index, and value from the parameter list.
        /// </summary>
        public override void Compile()
        {
            // I trim the parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // I find the equals sign to split left and right sides
            int eqIndex = raw.IndexOf('=');

            // If '=' is missing, the syntax is invalid
            if (eqIndex < 0)
                throw new CommandException("poke syntax:  poke arrayName index = value");

            // Left side contains the array name and index
            string leftPart = raw.Substring(0, eqIndex).Trim();

            // Right side contains the value
            string rightPart = raw.Substring(eqIndex + 1).Trim();

            // I split the left side into tokens
            string[] leftTokens = leftPart.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            // I need at least array name and index
            if (leftTokens.Length < 2)
                throw new CommandException("poke syntax:  poke arrayName index = value");

            _arrayName = leftTokens[0];
            _indexToken = leftTokens[1];
            _valueToken = rightPart;
        }

        /// <summary>
        /// This method executes the poke command.
        /// I update the array at the given index with the evaluated value.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("PokeCommand requires AppStoredProgram.");

            // I check if the array exists
            if (!prog.VariableExists(_arrayName))
                throw new CommandException($"Array '{_arrayName}' does not exist.");

            // I resolve the index value (can be literal, variable, or expression)
            int index = prog.ResolveInt(_indexToken);

            // I retrieve the actual array object
            object arr = GetArray(prog, _arrayName);

            if (arr is int[] intArr)
            {
                // I check bounds before updating the array
                if (index < 0 || index >= intArr.Length)
                    throw new CommandException($"Index {index} out of bounds for array '{_arrayName}'.");

                // I resolve the value and assign it
                intArr[index] = prog.ResolveInt(_valueToken);
            }
            else if (arr is double[] dblArr)
            {
                if (index < 0 || index >= dblArr.Length)
                    throw new CommandException($"Index {index} out of bounds for array '{_arrayName}'.");

                dblArr[index] = prog.ResolveDouble(_valueToken);
            }
            else
            {
                // If the variable is not an array, I throw an error
                throw new CommandException($"'{_arrayName}' is not an array.");
            }
        }

        /// <summary>
        /// This helper method retrieves the array from the program's internal variable store.
        /// I use reflection to access the private dictionary where variables are stored.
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