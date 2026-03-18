using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares an array variable in a BOOSE script.
    /// Syntax:  array type name size
    /// Examples:
    ///   array int scores 10
    ///   array real temps 5
    /// </summary>
    public class ArrayUnrestricted : Command, IAppCommand
    {
        private string _arrayType = "";
        private string _arrayName = "";
        private string _sizeToken = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            // ParameterList for "array int scores 10" is "int scores 10"
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
                throw new CommandException("array syntax:  array type name size  e.g. array int scores 10");

            _arrayType = parts[0].ToLowerInvariant();
            _arrayName = parts[1];
            _sizeToken = parts[2];
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("ArrayUnrestricted requires AppStoredProgram.");

            int size = prog.ResolveInt(_sizeToken);
            if (size < 1) throw new CommandException("Array size must be at least 1.");

            switch (_arrayType)
            {
                case "int":  prog.SetVar(_arrayName, new int[size]);    break;
                case "real": prog.SetVar(_arrayName, new double[size]); break;
                default:
                    throw new CommandException($"Unknown array type '{_arrayType}'. Use 'int' or 'real'.");
            }
        }
    }
}
