using BOOSE;
using System.Text;
using System;
using System.Collections.Generic;


namespace BariduleBOOSEapp
{
    /// <summary>
    /// This is my final unrestricted parser class.
    /// I use it to read the user's program line by line and turn each line into a BOOSE command object.
    /// It also handles commands with parameters properly across different command types such as arrays,
    /// loops, conditionals, and variable declarations.
    /// </summary>
    public class AppParser : IParser
    {
        /// <summary>
        /// I store the command factory here so I can create command objects dynamically from command names.
        /// </summary>
        private CommandFactory _factory;

        /// <summary>
        /// I keep a reference to the stored program so parsed commands can be linked to the current program.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// This constructor sets up my parser with the command factory and stored program it needs to work with.
        /// </summary>
        /// <param name="factory">The factory used to create command objects.</param>
        /// <param name="program">The stored program that holds parsed commands and variables.</param>
        public AppParser(CommandFactory factory, StoredProgram program)
        {
            _factory = factory;
            _program = program;
        }

        /// <summary>
        /// This method parses the full program text.
        /// I use it to split the input into lines, ignore comments or blank lines,
        /// and then pass each complete command to ParseCommand.
        /// </summary>
        /// <param name="programText">The full program text entered by the user.</param>
        public virtual void ParseProgram(string programText)
        {
            // If the program text is empty or only whitespace, there is nothing to parse.
            if (string.IsNullOrWhiteSpace(programText)) return;

            // I normalise line endings first so the program behaves consistently
            // regardless of how the text was entered or copied.
            string[] rawLines = programText.Replace("\r", "").Split('\n');

            // I use this buffer to join multi-line commands together when needed.
            StringBuilder lineBuffer = new StringBuilder();

            foreach (string rawLine in rawLines)
            {
                // I trim each line so leading and trailing spaces do not affect parsing.
                string trimmed = rawLine.Trim();

                // Here I skip empty lines and comment lines.
                // This allows the user to format their code more clearly without affecting execution.
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("*") || trimmed.StartsWith("'") || trimmed.StartsWith("//"))
                    continue;

                // If a line ends with a comma, I treat it as a command that continues onto the next line.
                // So instead of parsing it immediately, I keep buffering it.
                if (trimmed.EndsWith(","))
                {
                    lineBuffer.Append(trimmed).Append(" ");
                    continue;
                }
                else
                {
                    // Once the command is complete, I build the full command text from the buffer.
                    lineBuffer.Append(trimmed);
                    string fullCommand = lineBuffer.ToString().Trim();
                    lineBuffer.Clear();

                    try
                    {
                        // I then send the full command to ParseCommand so it can be turned into a BOOSE command object.
                        ParseCommand(fullCommand);
                    }
                    catch (Exception ex)
                    {
                        // I wrap the exception with the exact line that caused the problem
                        // so it is easier to debug and explain where the error happened.
                        throw new Exception($"Error on line '{fullCommand}': {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// This method parses a single line of code into an ICommand object.
        /// It identifies the command name, separates any parameters, handles special cases like end commands,
        /// and creates assignment commands when needed.
        /// </summary>
        /// <param name="line">A single line of program code.</param>
        /// <returns>The parsed command object, or null if the line is empty.</returns>
        public virtual ICommand ParseCommand(string line)
        {
            // First, I split the line into two parts:
            // the command name and the remaining parameter text.
            string[] parts = line.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return null;

            string commandName = parts[0].ToLower();
            string remainder = parts.Length > 1 ? parts[1].Trim() : "";

            // This fixes cases where commands like "end if" or "end for" are written with a space.
            // I combine them into the format expected by BOOSE, such as "endif" or "endfor".
            if (commandName == "end" && !string.IsNullOrWhiteSpace(remainder))
            {
                string firstWordOfRemainder = remainder.Split(' ')[0].ToLower();
                commandName = "end" + firstWordOfRemainder;

                // After joining the command name, I remove that part from the parameters
                // so it does not get treated as an unexpected extra argument.
                if (remainder.Length > firstWordOfRemainder.Length)
                    remainder = remainder.Substring(firstWordOfRemainder.Length).Trim();
                else
                    remainder = "";
            }

            ICommand command = null;
            try
            {
                // I try to create the command using the factory first.
                // This works for all recognised BOOSE commands.
                command = _factory.MakeCommand(commandName);
            }
            catch
            {
                // If the factory does not recognise the command,
                // I check whether the line is actually an assignment.
                if (line.Contains("=")) command = new AppAssignmentCommand(line);
                else throw new Exception($"Unknown command: '{commandName}'");
            }

            // This is an extra safety check in case the factory returns null.
            if (command == null)
            {
                if (line.Contains("=")) command = new AppAssignmentCommand(line);
                else throw new Exception($"Unknown command: '{commandName}'");
            }

            if (command is Command c)
            {
                // I set the command using the stored program and the remainder of the line as parameters.
                // Then I compile it so it is ready for execution.

                // Important note:
                // BOOSE's base Set() method already adds the command to the StoredProgram,
                // so I do not manually add it again here.
                // This avoids duplicate commands being inserted into the program.
                c.Set(_program, remainder);
                c.Compile();
            }

            return command;
        }
    }

    /// <summary>
    /// This is my custom unrestricted assignment command.
    /// I use it to handle variable assignment statements like x = 10 or y = x + 2
    /// without relying on the default BOOSE assignment restrictions.
    /// </summary>
    public class AppAssignmentCommand : Command
    {
        /// <summary>
        /// Stores the variable name on the left-hand side of the assignment.
        /// </summary>
        private string _varName = "";

        /// <summary>
        /// Stores the expression on the right-hand side of the assignment.
        /// </summary>
        private string _expression = "";

        /// <summary>
        /// Stores the full original assignment line so I can split and process it during compilation.
        /// </summary>
        private string _fullLine;

        /// <summary>
        /// This constructor takes in the full assignment line exactly as written by the user.
        /// </summary>
        /// <param name="line">The full assignment statement.</param>
        public AppAssignmentCommand(string line) { _fullLine = line; }

        /// <summary>
        /// I leave parameter checking empty here because assignment commands are handled manually
        /// through the full line rather than a normal parameter list.
        /// </summary>
        /// <param name="parameterList">The list of parameters passed to the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the assignment command by splitting the line at the equals sign.
        /// The left side becomes the variable name and the right side becomes the expression to evaluate.
        /// </summary>
        public override void Compile()
        {
            // I split only once at the first equals sign so the assignment is handled correctly.
            string[] parts = _fullLine.Split(new char[] { '=' }, 2);

            if (parts.Length == 2)
            {
                _varName = parts[0].Trim();
                _expression = parts[1].Trim();
            }
            else throw new CommandException("Invalid assignment syntax.");
        }

        /// <summary>
        /// This method executes the assignment command.
        /// I evaluate the expression and then store the result in the program
        /// using the most suitable data type.
        /// </summary>
        public override void Execute()
        {
            // I only continue if the current program is my custom AppStoredProgram,
            // because that contains the custom expression evaluation and variable handling logic I need.
            if (this.Program is AppStoredProgram appProg)
            {
                // I evaluate the right-hand side expression first.
                string result = appProg.EvaluateExpression(_expression);

                // Then I try to store the result in the most appropriate type.
                // I check int first, then double, then bool, and if none match I store it as a string.
                if (int.TryParse(result, out int intVal)) appProg.SetVar(_varName, intVal);
                else if (double.TryParse(result, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double dblVal)) appProg.SetVar(_varName, dblVal);
                else if (bool.TryParse(result, out bool boolVal)) appProg.SetVar(_varName, boolVal);
                else appProg.SetVar(_varName, result);
            }
        }
    }
}
