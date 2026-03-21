using BOOSE;
using System;
using System.Collections.Generic;
using System.Text;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Final unrestricted parser. 
    /// Universally handles parameters correctly for all command types (Arrays, Fors, Ifs, Ints).
    /// </summary>
    public class AppParser : IParser
    {
        private CommandFactory _factory;
        private StoredProgram _program;

        public AppParser(CommandFactory factory, StoredProgram program)
        {
            _factory = factory;
            _program = program;
        }

        public virtual void ParseProgram(string programText)
        {
            if (string.IsNullOrWhiteSpace(programText)) return;

            // Normalize line endings and split
            string[] rawLines = programText.Replace("\r", "").Split('\n');
            StringBuilder lineBuffer = new StringBuilder();

            foreach (string rawLine in rawLines)
            {
                string trimmed = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("*") || trimmed.StartsWith("'") || trimmed.StartsWith("//"))
                    continue;

                // Smart Joiner: If line ends with comma, keep buffering
                if (trimmed.EndsWith(","))
                {
                    lineBuffer.Append(trimmed).Append(" ");
                    continue;
                }
                else
                {
                    lineBuffer.Append(trimmed);
                    string fullCommand = lineBuffer.ToString().Trim();
                    lineBuffer.Clear();

                    try { ParseCommand(fullCommand); }
                    catch (Exception ex) { throw new Exception($"Error on line '{fullCommand}': {ex.Message}"); }
                }
            }
        }

        public virtual ICommand ParseCommand(string line)
        {
            // 1. Split the line into [CommandName] and [Remainder]
            string[] parts = line.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return null;

            string commandName = parts[0].ToLower();
            string remainder = parts.Length > 1 ? parts[1].Trim() : "";

            // 2. Fix "End Method/While/If/For" glue logic
            if (commandName == "end" && !string.IsNullOrWhiteSpace(remainder))
            {
                string firstWordOfRemainder = remainder.Split(' ')[0].ToLower();
                commandName = "end" + firstWordOfRemainder;

                // Remove the glued word from the parameters to prevent "unexpected parameter" errors
                if (remainder.Length > firstWordOfRemainder.Length)
                    remainder = remainder.Substring(firstWordOfRemainder.Length).Trim();
                else
                    remainder = "";
            }

            ICommand command = null;
            try
            {
                command = _factory.MakeCommand(commandName);
            }
            catch
            {
                // Fallback for assignments
                if (line.Contains("=")) command = new AppAssignmentCommand(line);
                else throw new Exception($"Unknown command: '{commandName}'");
            }

            if (command == null)
            {
                if (line.Contains("=")) command = new AppAssignmentCommand(line);
                else throw new Exception($"Unknown command: '{commandName}'");
            }

            // 3. THE UNIVERSAL FIX FOR ALL COMMANDS:
            // BOOSE universally expects ONLY the parameters (remainder) to be passed to Set().
            // Passing the full line breaks variable declarations, loops, arrays, and condition parsing.
            if (command is Command c)
            {
                c.Set(_program, remainder);
                c.Compile();
                _program.Add(c);
            }

            return command;
        }
    }

    /// <summary>
    /// Custom unrestricted assignment command.
    /// </summary>
    public class AppAssignmentCommand : Command
    {
        private string _varName = "";
        private string _expression = "";
        private string _fullLine;

        public AppAssignmentCommand(string line) { _fullLine = line; }

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string[] parts = _fullLine.Split(new char[] { '=' }, 2);
            if (parts.Length == 2)
            {
                _varName = parts[0].Trim();
                _expression = parts[1].Trim();
            }
            else throw new CommandException("Invalid assignment syntax.");
        }

        public override void Execute()
        {
            if (this.Program is AppStoredProgram appProg)
            {
                string result = appProg.EvaluateExpression(_expression);
                if (int.TryParse(result, out int intVal)) appProg.SetVar(_varName, intVal);
                else if (double.TryParse(result, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double dblVal)) appProg.SetVar(_varName, dblVal);
                else if (bool.TryParse(result, out bool boolVal)) appProg.SetVar(_varName, boolVal);
                else appProg.SetVar(_varName, result);
            }
        }
    }
}