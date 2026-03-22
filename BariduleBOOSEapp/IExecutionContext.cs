using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This interface defines the execution control features used by my control-flow commands.
    /// It is implemented by AppStoredProgram and allows commands like while, for, if and call
    /// to control how the program runs.
    /// </summary>
    public interface IExecutionContext
    {
        /// <summary>
        /// Represents the current position in the program.
        /// When I set Counter, it controls which command executes next.
        /// </summary>
        int Counter { get; set; }

        /// <summary>
        /// Provides access to the full list of commands so I can scan for matching control-flow blocks.
        /// </summary>
        IReadOnlyList<ICommand> Commands { get; }

        /// <summary>
        /// I use this to register a method name with its starting index in the command list.
        /// </summary>
        void RegisterMethod(string name, int startIndex);

        /// <summary>
        /// I use this to get the starting index of a method when it is called.
        /// </summary>
        int GetMethodIndex(string name);

        /// <summary>
        /// I push a return address onto the call stack before jumping into a method.
        /// </summary>
        void PushCallStack(int returnAddress);

        /// <summary>
        /// I pop the return address from the stack when a method finishes execution.
        /// </summary>
        int PopCallStack();
    }
}