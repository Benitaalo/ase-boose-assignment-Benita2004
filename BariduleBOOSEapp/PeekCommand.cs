using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Reads a value from a specific index in an array into a variable.
    ///
    /// Syntax:
    ///   peek variableName = arrayName index
    ///
    /// Examples:
    ///   peek x = nums 5
    ///   peek y = prices 3
    /// </summary>
    public class PeekCommand : Command, IAppCommand
    {
        private string _varName = "";
        private string _arrayName = "";
        private string _indexToken = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            // ParameterList: "x = nums 5"
            string raw = ParameterList?.Trim() ?? "";
            int eqIndex = raw.IndexOf('=');
            if (eqIndex < 0)
                throw new CommandException("peek syntax:  peek variableName = arrayName index");

            _varName = raw.Substring(0, eqIndex).Trim();
            string rightPart = raw.Substring(eqIndex + 1).Trim(); // "nums 5"

            string[] rightTokens = rightPart.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (rightTokens.Length < 2)
                throw new CommandException("peek syntax:  peek variableName = arrayName index");

            _arrayName = rightTokens[0];
            _indexToken = rightTokens[1];
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("PeekCommand requires AppStoredProgram.");

            if (!prog.VariableExists(_arrayName))
                throw new CommandException($"Array '{_arrayName}' does not exist.");

            int index = prog.ResolveInt(_indexToken);
            object arr = GetArray(prog, _arrayName);

            if (arr is int[] intArr)
            {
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
                throw new CommandException($"'{_arrayName}' is not an array.");
            }
        }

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