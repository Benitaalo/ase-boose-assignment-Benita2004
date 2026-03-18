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

            // Register NOW at compile time so poke/peek can find it during parsing
            if (Program is AppStoredProgram prog)
            {
                switch (_arrayType)
                {
                    case "int": prog.SetVar(_arrayName, new int[_arraySize]); break;
                    case "real": prog.SetVar(_arrayName, new double[_arraySize]); break;
                }
            }
        }

        public override void Execute()
        {
            // Already registered in Compile() — nothing extra needed
        }
    }
}