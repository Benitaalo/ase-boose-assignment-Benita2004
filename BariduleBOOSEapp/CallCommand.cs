using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command is used to call a method defined in the program.
    /// It retrieves the method location, assigns any passed arguments,
    /// and then jumps execution to the method body.
    /// </summary>
    public class CallCommand : Command, IAppCommand
    {
        /// <summary>
        /// Stores the name of the method being called.
        /// </summary>
        private string _methodName = "";

        /// <summary>
        /// Stores any arguments passed into the method call.
        /// </summary>
        private string[] _passedArguments = new string[0];

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        /// <param name="parameterList">The parameters passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the call command.
        /// I extract the method name and any arguments from the parameter list.
        /// </summary>
        public override void Compile()
        {
            // I first get the raw parameter string and trim it
            string paramString = (this.ParameterList ?? "").Trim();

            // I split the input by spaces and commas to separate method name and arguments
            string[] parts = paramString.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length > 0)
            {
                // The first part is always the method name
                _methodName = parts[0].ToLowerInvariant();

                // The rest are arguments passed into the method
                _passedArguments = new string[parts.Length - 1];
                System.Array.Copy(parts, 1, _passedArguments, 0, parts.Length - 1);
            }

            // If no method name is provided, I throw an error
            if (_methodName.Length == 0)
                throw new CommandException("call requires a method name.");
        }

        /// <summary>
        /// This method executes the method call.
        /// I locate the method, assign argument values to parameters,
        /// and then move execution to the method body.
        /// </summary>
        public override void Execute()
        {
            // I retrieve the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("CallCommand requires AppStoredProgram.");

            // I get the index where the method is defined
            int methodIndex = prog.GetMethodIndex(_methodName);

            // If the method does not exist, I throw an error
            if (methodIndex < 0)
                throw new CommandException($"Method '{_methodName}' has not been defined.");

            // I access the method command to retrieve its parameters
            if (prog.Commands[methodIndex] is Command methodCmd)
            {
                string methodParams = (methodCmd.ParameterList ?? "").Trim();

                // I split the method definition to extract parameter names
                string[] methodParts = methodParams.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                int startIdx = 1;

                // If the method starts with a return type, I skip it
                if (methodParts.Length > 0 &&
                    (methodParts[0].ToLowerInvariant() == "int" || methodParts[0].ToLowerInvariant() == "real"))
                {
                    startIdx = 2;
                }

                int argIndex = 0;

                // I loop through the method parameters and assign argument values
                for (int i = startIdx; i < methodParts.Length; i++)
                {
                    string word = methodParts[i];
                    string lowerWord = word.ToLowerInvariant();

                    // I skip type keywords when assigning values
                    if (lowerWord == "int" || lowerWord == "real" || lowerWord == "boolean")
                        continue;

                    if (argIndex < _passedArguments.Length)
                    {
                        string argValue = _passedArguments[argIndex];

                        // I evaluate the argument in case it is an expression
                        string evaluated = prog.EvaluateExpression(argValue);

                        // Then I store it using the correct data type
                        if (int.TryParse(evaluated, out int intVal)) prog.SetVar(word, intVal);
                        else if (double.TryParse(evaluated, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double dblVal)) prog.SetVar(word, dblVal);
                        else if (bool.TryParse(evaluated, out bool boolVal)) prog.SetVar(word, boolVal);
                        else prog.SetVar(word, evaluated);

                        argIndex++;
                    }
                }
            }

            // I push the current position onto the call stack so I can return after the method finishes
            prog.PushCallStack(prog.Counter);

            // I then jump execution to the method body (skipping the definition line)
            prog.Counter = methodIndex + 1;
        }
    }
}