using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Calls a user-defined method by name.
    /// Syntax:  call methodName
    /// </summary>
    public class CallCommand : Command, IAppCommand
    {
        private string _methodName = "";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            _methodName = (ParameterList?.Trim() ?? "").ToLowerInvariant();
            if (_methodName.Length == 0)
                throw new CommandException("call requires a method name,  e.g.: call drawSquare");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("CallCommand requires AppStoredProgram.");

            int methodIndex = prog.GetMethodIndex(_methodName);
            if (methodIndex < 0)
                throw new CommandException($"Method '{_methodName}' has not been defined.");

            prog.PushCallStack(prog.Counter);
            prog.Counter = methodIndex;
        }
    }
}
