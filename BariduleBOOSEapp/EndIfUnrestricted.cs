using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the end of an IF or IF/ELSE block.
    /// No special action is needed here — execution simply continues
    /// to the next instruction naturally.
    /// The class must exist so IfUnrestricted and ElseUnrestricted
    /// can identify it by type when scanning the command list.
    /// </summary>
    public class EndIfUnrestricted : Command, IAppCommand
    {
        /// <summary>No parameters required.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Nothing to compile.</summary>
        public override void Compile() { }

        /// <summary>Does nothing — execution continues to the next command.</summary>
        public override void Execute() { }
    }
}
