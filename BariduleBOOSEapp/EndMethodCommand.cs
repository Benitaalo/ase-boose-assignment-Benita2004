using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the end of a method body.
    ///
    /// When execution reaches endmethod it pops the return address from
    /// AppStoredProgram's call stack and sets Counter to that address,
    /// returning control to the instruction after the matching call.
    ///
    /// If execution reaches endmethod without a prior call (i.e. the
    /// program fell through into a method body), an exception is thrown.
    /// </summary>
    public class EndMethodCommand : Command, IAppCommand
    {
        /// <summary>No parameters required.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Nothing to compile.</summary>
        public override void Compile() { }

        /// <summary>
        /// Pops the return address from the call stack and jumps Counter there.
        /// </summary>
        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("EndMethodCommand requires AppStoredProgram.");

            // PopCallStack throws StoredProgramException if stack is empty
            int returnAddress = prog.PopCallStack();
            prog.Counter = returnAddress;
        }
    }
}
