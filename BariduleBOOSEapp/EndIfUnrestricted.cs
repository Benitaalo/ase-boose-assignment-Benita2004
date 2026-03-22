using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command marks the end of an if or if/else block.
    /// I use this class so other commands such as IfUnrestricted and ElseUnrestricted
    /// can recognise where the conditional block finishes.
    /// No extra action is needed here because execution continues naturally.
    /// </summary>
    public class EndIfUnrestricted : Command, IAppCommand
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
        /// This method does nothing because once endif is reached,
        /// execution should just continue to the next command.
        /// </summary>
        public override void Execute() { }
    }
}