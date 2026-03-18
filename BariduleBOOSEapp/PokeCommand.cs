using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Sets a value at a specific index in an array variable.
    ///
    /// Syntax:
    ///   poke arrayName index = value
    ///
    /// Examples:
    ///   poke nums 5 = 99
    ///   poke prices 3 = 12.5
    /// </summary>
    public class PokeCommand : Command, IAppCommand
    {
        private string _arrayName = "";
        private string _indexToken = "0";
        private string _valueToken = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            // ParameterList: "nums 5 = 99"
            string raw = ParameterList?.Trim() ?? "";
            int eqIndex = raw.IndexOf('=');
            if (eqIndex < 0)
                throw new CommandException("poke syntax:  poke arrayName index = value");

            string leftPart = raw.Substring(0, eqIndex).Trim();   // "nums 5"
            string rightPart = raw.Substring(eqIndex + 1).Trim();  // "99"

            string[] leftTokens = leftPart.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (leftTokens.Length < 2)
                throw new CommandException("poke syntax:  poke arrayName index = value");

            _arrayName = leftTokens[0];
            _indexToken = leftTokens[1];
            _valueToken = rightPart;
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("PokeCommand requires AppStoredProgram.");

            if (!prog.VariableExists(_arrayName))
                throw new CommandException($"Array '{_arrayName}' does not exist.");

            int index = prog.ResolveInt(_indexToken);
            string rawValue = prog.GetVarValue(_arrayName);

            // Determine array type and update
            object arr = GetArray(prog, _arrayName);

            if (arr is int[] intArr)
            {
                if (index < 0 || index >= intArr.Length)
                    throw new CommandException($"Index {index} out of bounds for array '{_arrayName}'.");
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
                throw new CommandException($"'{_arrayName}' is not an array.");
            }
        }

        private static object GetArray(AppStoredProgram prog, string name)
        {
            // Use reflection to get the raw object from _vars
            var field = typeof(AppStoredProgram).GetField("_vars",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var dict = field?.GetValue(prog) as System.Collections.Generic.Dictionary<string, object>;
            if (dict != null && dict.TryGetValue(name, out object val))
                return val;
            return null;
        }
    }
}