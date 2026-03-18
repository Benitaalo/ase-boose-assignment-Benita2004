using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
	/// <summary>
	/// Provides the execution-control features needed by control-flow commands.
	/// Implemented by AppStoredProgram.
	///
	/// Control-flow commands (while, for, if, call) use this interface to:
	///   - Read and set the program counter (Counter) to jump to different instructions.
	///   - Scan the Commands list to find matching end-tokens (endwhile, endfor, etc.).
	///   - Register and call user-defined methods.
	/// </summary>
	public interface IExecutionContext
	{
		/// <summary>
		/// The current program counter.
		/// AppStoredProgram.Run() pre-increments this before each Execute(),
		/// so setting Counter = N causes Commands[N] to execute next.
		/// </summary>
		int Counter { get; set; }

		/// <summary>Read-only list of all stored commands, used to scan for matching tokens.</summary>
		IReadOnlyList<ICommand> Commands { get; }

		/// <summary>Registers a named method at a specific command-list index.</summary>
		void RegisterMethod(string name, int startIndex);

		/// <summary>Returns the start index of a named method, or -1 if not found.</summary>
		int GetMethodIndex(string name);

		/// <summary>Pushes a return address onto the method call stack.</summary>
		void PushCallStack(int returnAddress);

		/// <summary>Pops and returns the top return address from the call stack.</summary>
		int PopCallStack();
	}
}