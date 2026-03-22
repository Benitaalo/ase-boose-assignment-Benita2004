using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Custom command factory for the Baridule BOOSE application.
    /// Implements the Factory Design Pattern to route keywords to unrestricted command classes.
    /// </summary>
    public class BenitaAppCommandFactory : CommandFactory
    {
        /// <summary>
        /// Creates and returns the correct ICommand object for the given keyword.
        /// </summary>
        /// <param name="commandType">Keyword from the BOOSE script (case-insensitive).</param>
        /// <returns>A new command object ready for Compile() and Execute().</returns>
        public override ICommand MakeCommand(string commandType)
        {
            if (commandType == null) throw new ArgumentNullException(nameof(commandType));
            commandType = commandType.Trim().ToLowerInvariant();

            // ── Movement ─────────────────────────────────────────────────────────
            if (commandType == "moveto") return new MoveTounrestricted();
            if (commandType == "drawto") return new DrawTo();

            // ── Shapes ───────────────────────────────────────────────────────────
            if (commandType == "circle") return new Circleunrestricted();
            if (commandType == "rect") return new Rectunrestricted();
            if (commandType == "tri") return new Triunrestricted();

            // ── Colour ───────────────────────────────────────────────────────────
            if (commandType == "pen" || commandType == "setcolour") return new SetPenColourCommand();

            // ── Text ─────────────────────────────────────────────────────────────
            if (commandType == "write") return new WriteTextCommand();

            // ── Variables & Arrays ───────────────────────────────────────────────
            if (commandType == "int") return new IntUnrestricted();
            if (commandType == "real") return new RealUnrestricted();
            if (commandType == "bool" || commandType == "boolean") return new BoolUnrestricted();
            if (commandType == "array") return new ArrayUnrestricted();
            if (commandType == "poke") return new PokeCommand();
            if (commandType == "peek") return new PeekCommand();

            // ── Control Flow — If ─────────────────────────────────────────────────
            if (commandType == "if") return new IfUnrestricted();
            if (commandType == "else") return new ElseUnrestricted();
            if (commandType == "endif") return new EndIfUnrestricted();

            // ── Control Flow — While ──────────────────────────────────────────────
            if (commandType == "while") return new WhileUnrestricted();
            if (commandType == "endwhile") return new EndWhileUnrestricted();

            // ── Control Flow — For ────────────────────────────────────────────────
            if (commandType == "for") return new ForUnrestricted();
            if (commandType == "endfor") return new EndForUnrestricted();

            // ── Generic 'end' — routes to correct end class based on context ──────
            // The AppParser normalises "end if" → "endif", "end for" → "endfor" etc.
            // Plain "end" on its own is treated as endfor (most common bare end usage).
            if (commandType == "end") return new EndForUnrestricted();

            // ── Methods ───────────────────────────────────────────────────────────
            if (commandType == "method") return new MethodCommand();
            if (commandType == "endmethod") return new EndMethodCommand();
            if (commandType == "call") return new CallCommand();

            // ── Fallback to BOOSE built-in commands ───────────────────────────────
            return base.MakeCommand(commandType);
        }
    }
}