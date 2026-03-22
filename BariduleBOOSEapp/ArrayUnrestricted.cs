using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This class is my unrestricted array declaration command.
    /// I use it to declare an array variable and register it early during Compile()
    /// so BOOSE can recognise it when validating commands such as poke and peek.
    /// 
    /// Expected syntax:
    /// array type name size
    /// </summary>
    public class ArrayUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the array type entered by the user, for example int or real.
        /// </summary>
        private string _arrayType = "";

        /// <summary>
        /// Stores the name of the array variable.
        /// </summary>
        private string _arrayName = "";

        /// <summary>
        /// Stores the size of the array.
        /// </summary>
        private int _arraySize = 0;

        /// <summary>
        /// I kept this field because some of my unit tests inject values into it using reflection.
        /// </summary>
        private string _sizeToken = "";

        /// <summary>
        /// I leave parameter checking empty here because I handle the command parsing manually in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the array declaration.
        /// I use it to split the parameters, validate the syntax, store the type, name and size,
        /// and then register the array straight away so BOOSE can detect it during parsing.
        /// </summary>
        public override void Compile()
        {
            // I read the raw parameter text and trim it first to avoid issues with extra spaces.
            string raw = ParameterList?.Trim() ?? "";

            // Then I split the command into parts using spaces or tabs.
            string[] parts = raw.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // The array command must contain at least type, name and size.
            if (parts.Length < 3)
                throw new CommandException("array syntax:  array type name size");

            // I store the type and name of the array here.
            _arrayType = parts[0].ToLowerInvariant();
            _arrayName = parts[1];

            // The size must be a valid positive integer.
            if (!int.TryParse(parts[2], out _arraySize) || _arraySize < 1)
                throw new CommandException("Array size must be a positive integer.");

            // I register the array during Compile() so commands like poke and peek
            // can already find it while the program is still being parsed.
            if (Program is AppStoredProgram prog)
                StoreArray(prog);
        }

        /// <summary>
        /// This method executes the array declaration at runtime.
        /// I use it to validate the type again and make sure the array is stored in the program.
        /// </summary>
        public override void Execute()
        {
            // I retrieve the correct AppStoredProgram linked to this command.
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("ArrayUnrestricted requires AppStoredProgram.");

            // I validate the type here as well so invalid types are still caught properly at runtime,
            // and this also helps my unit tests return the expected CommandException.
            if (_arrayType != "int" && _arrayType != "real")
                throw new CommandException(
                    $"Unknown array type '{_arrayType}'. Use 'int' or 'real'.");

            // I store the array again during execution in case Compile() ran before Program was available.
            StoreArray(prog);
        }

        /// <summary>
        /// This helper method creates and stores the array in the program
        /// based on the declared type and size.
        /// </summary>
        /// <param name="prog">The AppStoredProgram where the array should be stored.</param>
        private void StoreArray(AppStoredProgram prog)
        {
            switch (_arrayType)
            {
                // If the array type is int, I create an integer array of the requested size.
                case "int": prog.SetVar(_arrayName, new int[_arraySize]); break;

                // If the array type is real, I create a double array of the requested size.
                case "real": prog.SetVar(_arrayName, new double[_arraySize]); break;

                // Any other type is invalid for this command.
                default:
                    throw new CommandException(
                        $"Unknown array type '{_arrayType}'. Use 'int' or 'real'.");
            }
        }
    }
}