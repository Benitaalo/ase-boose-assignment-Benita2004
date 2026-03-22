using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This is my custom command factory.
    /// I use it to map user-written commands to the correct command classes.
    /// It allows me to override BOOSE defaults and use my unrestricted versions instead.
    /// </summary>
    public class BenitaAppCommandFactory : CommandFactory
    {
        /// <summary>
        /// This method creates and returns the correct command object
        /// based on the keyword entered in the program.
        /// </summary>
        /// <param name="commandType">The command keyword entered by the user.</param>
        /// <returns>The corresponding ICommand object.</returns>
        public override ICommand MakeCommand(string commandType)
        {
            // I first check if the command type is null to avoid runtime errors
            if (commandType == null) throw new ArgumentNullException(nameof(commandType));

            // I normalise the input so comparisons are consistent regardless of how the user types it
            commandType = commandType.Trim().ToLowerInvariant();

            // Here I handle movement commands
            if (commandType == "moveto") return new MoveTounrestricted();
            if (commandType == "drawto") return new DrawTo();

            // Here I handle shape drawing commands
            if (commandType == "circle") return new Circleunrestricted();
            if (commandType == "rect") return new Rectunrestricted();
            if (commandType == "tri") return new Triunrestricted();

            // Here I handle pen colour commands
            if (commandType == "pen" || commandType == "setcolour") return new SetPenColourCommand();

            // Here I handle writing text to the canvas
            if (commandType == "write") return new WriteTextCommand();

            // Here I handle variable and array related commands
            if (commandType == "int") return new IntUnrestricted();
            if (commandType == "real") return new RealUnrestricted();
            if (commandType == "bool" || commandType == "boolean") return new BoolUnrestricted();
            if (commandType == "array") return new ArrayUnrestricted();
            if (commandType == "poke") return new PokeCommand();
            if (commandType == "peek") return new PeekCommand();

            // Here I handle if statement commands
            if (commandType == "if") return new IfUnrestricted();
            if (commandType == "else") return new ElseUnrestricted();
            if (commandType == "endif") return new EndIfUnrestricted();

            // Here I handle while loop commands
            if (commandType == "while") return new WhileUnrestricted();
            if (commandType == "endwhile") return new EndWhileUnrestricted();

            // Here I handle for loop commands
            if (commandType == "for") return new ForUnrestricted();
            if (commandType == "endfor") return new EndForUnrestricted();

            // If the user just writes "end", I treat it as endfor by default
            if (commandType == "end") return new EndForUnrestricted();

            // Here I handle method-related commands
            if (commandType == "method") return new MethodCommand();
            if (commandType == "endmethod") return new EndMethodCommand();
            if (commandType == "call") return new CallCommand();

            // If none of my custom commands match, I fall back to BOOSE's built-in commands
            return base.MakeCommand(commandType);
        }
    }
}