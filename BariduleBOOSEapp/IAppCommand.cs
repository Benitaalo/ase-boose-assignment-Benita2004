using BOOSE;

namespace BariduleBOOSEapp
{
	/// <summary>
	/// Base interface for all custom BOOSE commands in this application.
	/// Extends the BOOSE ICommand interface so every custom command shares
	/// a common contract and can be used wherever ICommand is expected.
	/// </summary>
	public interface IAppCommand : ICommand
	{
		// Inherits Execute(), Compile(), CheckParameters() from BOOSE.ICommand.
		// Add application-wide shared behaviour here if needed in future.
	}
}