using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares an array variable. Array is registered at Compile() time
    /// so BOOSE's parser can find it when validating poke/peek commands.
    ///
    /// Syntax:  array type name size
    /// </summary>
    public class ArrayUnrestricted : Command, IAppCommand
    {
        private string _arrayType = "";
        private string _arrayName = "";
        private int _arraySize = 0;
        // Kept for unit tests that inject via reflection
        private string _sizeToken = "";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
                throw new CommandException("array syntax:  array type name size");

            _arrayType = parts[0].ToLowerInvariant();
            _arrayName = parts[1];

            if (!int.TryParse(parts[2], out _arraySize) || _arraySize < 1)
                throw new CommandException("Array size must be a positive integer.");

            // Register at Compile() time so poke/peek can find the array during parsing
            if (Program is AppStoredProgram prog)
                StoreArray(prog);
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("ArrayUnrestricted requires AppStoredProgram.");

            // Validate type — ensures unit tests get CommandException for invalid types
            if (_arrayType != "int" && _arrayType != "real")
                throw new CommandException(
                    $"Unknown array type '{_arrayType}'. Use 'int' or 'real'.");

            // Re-store at runtime (handles case where Compile() didn't have Program yet)
            StoreArray(prog);
        }

        private void StoreArray(AppStoredProgram prog)
        {
            switch (_arrayType)
            {
                case "int": prog.SetVar(_arrayName, new int[_arraySize]); break;
                case "real": prog.SetVar(_arrayName, new double[_arraySize]); break;
                default:
                    throw new CommandException(
                        $"Unknown array type '{_arrayType}'. Use 'int' or 'real'.");
            }
        }
    }
}