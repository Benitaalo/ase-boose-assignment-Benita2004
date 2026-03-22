using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command marks the end of a method.
    /// When execution reaches here, I return control back to where the method was called from
    /// by using the call stack stored in AppStoredProgram.
    /// </summary>
    public class EndMethodCommand : Command, IAppCommand
    {
        /// <summary>
        /// I leave this empty because this command does not take any parameters.
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// No compile logic is needed for this command.
        /// </summary>
        public override void Compile() { }

        /// <summary>
        /// This method executes the endmethod command.
        /// I pop the return address from the call stack and set the counter
        /// so execution continues from where the method was originally called.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("EndMethodCommand requires AppStoredProgram.");

            // I retrieve the return address from the call stack
            // If the stack is empty, this will throw an exception automatically
            int returnAddress = prog.PopCallStack();

            // I set the program counter so execution resumes after the call
            prog.Counter = returnAddress;
        }
    }
}