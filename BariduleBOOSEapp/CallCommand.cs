using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    public class CallCommand : Command, IAppCommand
    {
        private string _methodName = "";
        private string[] _passedArguments = new string[0];

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string paramString = (this.ParameterList ?? "").Trim();
            string[] parts = paramString.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length > 0)
            {
                _methodName = parts[0].ToLowerInvariant();
                _passedArguments = new string[parts.Length - 1];
                System.Array.Copy(parts, 1, _passedArguments, 0, parts.Length - 1);
            }

            if (_methodName.Length == 0)
                throw new CommandException("call requires a method name.");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null) throw new CommandException("CallCommand requires AppStoredProgram.");

            int methodIndex = prog.GetMethodIndex(_methodName);
            if (methodIndex < 0)
                throw new CommandException($"Method '{_methodName}' has not been defined.");

            if (prog.Commands[methodIndex] is Command methodCmd)
            {
                string methodParams = (methodCmd.ParameterList ?? "").Trim();
                string[] methodParts = methodParams.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                int startIdx = 1;
                if (methodParts.Length > 0 && (methodParts[0].ToLowerInvariant() == "int" || methodParts[0].ToLowerInvariant() == "real"))
                {
                    startIdx = 2;
                }

                int argIndex = 0;
                for (int i = startIdx; i < methodParts.Length; i++)
                {
                    string word = methodParts[i];
                    string lowerWord = word.ToLowerInvariant();

                    if (lowerWord == "int" || lowerWord == "real" || lowerWord == "boolean")
                        continue;

                    if (argIndex < _passedArguments.Length)
                    {
                        string argValue = _passedArguments[argIndex];
                        string evaluated = prog.EvaluateExpression(argValue);

                        if (int.TryParse(evaluated, out int intVal)) prog.SetVar(word, intVal);
                        else if (double.TryParse(evaluated, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double dblVal)) prog.SetVar(word, dblVal);
                        else if (bool.TryParse(evaluated, out bool boolVal)) prog.SetVar(word, boolVal);
                        else prog.SetVar(word, evaluated);

                        argIndex++;
                    }
                }
            }

            prog.PushCallStack(prog.Counter);

            // CRITICAL FIX: Jump to the body of the method, skipping the definition line
            prog.Counter = methodIndex + 1;
        }
    }
}