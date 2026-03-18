using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Custom command factory for the Baridule BOOSE application.
    /// Implements the Factory Design Pattern — the sole responsibility of this
    /// class is to decide which concrete command object to create for a given keyword.
    ///
    /// All application-specific commands are registered here.
    /// If a keyword is not recognised it falls through to the BOOSE base factory
    /// so built-in BOOSE commands (drawto, etc.) still work.
    /// </summary>
    public class BenitaAppCommandFactory : CommandFactory
    {
        /// <summary>
        /// Creates and returns the correct ICommand object for the given keyword.
        /// </summary>
        /// <param name="commandType">Keyword from the BOOSE script (case-insensitive).</param>
        /// <returns>A new command object ready for Compile() and Execute().</returns>
        /// <exception cref="ArgumentNullException">Thrown when commandType is null.</exception>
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
            if (commandType == "pen") return new SetPenColourCommand();
            if (commandType == "setcolour") return new SetPenColourCommand();

            // ── Text ─────────────────────────────────────────────────────────────
            if (commandType == "write") return new WriteTextCommand();

            // ── Variables ────────────────────────────────────────────────────────
            if (commandType == "int") return new IntUnrestricted();
            if (commandType == "real") return new RealUnrestricted();
            if (commandType == "bool") return new BoolUnrestricted();
            if (commandType == "array") return new ArrayUnrestricted();
            if (commandType == "poke") return new PokeCommand();
            if (commandType == "peek") return new PeekCommand();
            if (commandType == "bool" || commandType == "boolean") return new BoolUnrestricted();

            // ── Control flow — while ──────────────────────────────────────────────
            if (commandType == "while") return new WhileUnrestricted();
            if (commandType == "endwhile") return new EndWhileUnrestricted();

            // ── Control flow — for ────────────────────────────────────────────────
            if (commandType == "for") return new ForUnrestricted();
            if (commandType == "endfor") return new EndForUnrestricted();

            // ── Control flow — if / else ──────────────────────────────────────────
            if (commandType == "if") return new IfUnrestricted();
            if (commandType == "else") return new ElseUnrestricted();
            if (commandType == "endif") return new EndIfUnrestricted();

            // ── Methods ───────────────────────────────────────────────────────────
            if (commandType == "method") return new MethodCommand();
            if (commandType == "endmethod") return new EndMethodCommand();
            if (commandType == "call") return new CallCommand();

            // ── Fallback to BOOSE built-in commands ───────────────────────────────
            return base.MakeCommand(commandType);
        }
    }
}