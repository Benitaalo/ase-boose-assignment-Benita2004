using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This is my own version of StoredProgram which replaces the restricted BOOSE one.
    /// Instead of using BOOSE's limited variable system, I store variables in a Dictionary.
    /// The program still runs using a Program Counter (PC) like a real interpreter.
    /// </summary>
    public class AppStoredProgram : IStoredProgram
    {
        /// <summary>
        /// List of all parsed commands in the program, in order.
        /// </summary>
        private readonly List<Command> commands = new List<Command>();

        /// <summary>
        /// Simple variable table that maps variable names to their values.
        /// This removes the variable limits that exist in the BOOSE DLL.
        /// </summary>
        private readonly Dictionary<string, object> variables =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Program Counter. This tells us which command is currently executing.
        /// Commands like IF and WHILE can change this to control program flow.
        /// </summary>
        public int PC { get; set; } = 0;

        /// <summary>
        /// Adds a command to the program and immediately compiles it.
        /// Compile is important because BOOSE uses it to match blocks like IF/ELSE/END.
        /// </summary>
        public int Add(Command c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));

            commands.Add(c);

            // Compile now so block matching and parameter processing happens early
            c.Compile();

            return commands.Count - 1;
        }

        /// <summary>
        /// Returns true if there are still commands left to run.
        /// </summary>
        public bool Commandsleft()
        {
            return PC >= 0 && PC < commands.Count;
        }

        /// <summary>
        /// Resets execution so the program can run again from the start.
        /// </summary>
        public void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Executes the program one command at a time using the program counter.
        /// If a command changes PC itself (like IF or WHILE), we do not auto-increment it.
        /// </summary>
        public void Run()
        {
            while (Commandsleft())
            {
                int before = PC;

                commands[PC].Execute();

                // If the command did not move PC itself, go to the next line
                if (PC == before)
                {
                    PC++;
                }
            }
        }

        /// <summary>
        /// Checks if a variable already exists in the dictionary.
        /// </summary>
        public bool VariableExists(string varName)
        {
            if (string.IsNullOrWhiteSpace(varName)) return false;
            return variables.ContainsKey(varName.Trim());
        }

        /// <summary>
        /// Gets a variable value and returns it as a string (BOOSE expects strings).
        /// Throws an error if the variable does not exist.
        /// </summary>
        public string GetVarValue(string varName)
        {
            varName = (varName ?? "").Trim();

            if (!VariableExists(varName))
                throw new StoredProgramException($"Variable '{varName}' does not exist.");

            object value = variables[varName];

            if (value is int i) return i.ToString();
            if (value is double d) return d.ToString();
            if (value is int[] ia) return string.Join(",", ia);
            if (value is double[] da) return string.Join(",", da);

            return value?.ToString() ?? "";
        }

        /// <summary>
        /// Adds a variable using BOOSE's Evaluation object.
        /// I still support this so existing BOOSE commands continue to work.
        /// </summary>
        public void AddVariable(Evaluation variable)
        {
            if (variable == null) throw new ArgumentNullException(nameof(variable));

            string name = (variable.VarName ?? "").Trim();
            if (name.Length == 0)
                throw new StoredProgramException("Variable name cannot be empty.");

            variables[name] = variable.Value;
        }

        /// <summary>
        /// Helper method used by my unrestricted variable commands.
        /// This directly stores typed values in the variable table.
        /// </summary>
        public void SetVar(string name, object value)
        {
            name = (name ?? "").Trim();

            if (name.Length == 0)
                throw new StoredProgramException("Variable name cannot be empty.");

            variables[name] = value;
        }

        /// <summary>
        /// Checks if text looks like an expression instead of a plain number.
        /// This is simple on purpose and only supports basic maths and comparisons.
        /// </summary>
        public bool IsExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return false;

            string exp = expression.Trim();

            return exp.Contains("+") || exp.Contains("-") || exp.Contains("*") || exp.Contains("/") ||
                   exp.Contains("<") || exp.Contains(">") || exp.Contains("=") ||
                   exp.Contains("(") || exp.Contains(")");
        }

        /// <summary>
        /// Evaluates expressions like control less than 10 by replacing variable names
        /// with their values, then using DataTable.Compute to calculate the result.
        /// This avoids rewriting a full expression parser for the assignment.
        /// </summary>
        public string EvaluateExpression(string exp)
        {
            if (string.IsNullOrWhiteSpace(exp))
                throw new StoredProgramException("Expression is empty.");

            string working = exp.Trim();

            // Replace variable names with values before evaluation
            foreach (var kv in variables)
            {
                string name = kv.Key;
                object val = kv.Value;

                string replaceWith;

                if (val is int i) replaceWith = i.ToString();
                else if (val is double d) replaceWith = d.ToString();
                else if (val is string s) replaceWith = s;
                else
                    throw new StoredProgramException(
                        $"Variable '{name}' cannot be used inside an expression.");

                // Word boundary stops partial replacements (e.g. x inside max)
                working = Regex.Replace(
                    working,
                    $@"\b{name}\b",
                    replaceWith,
                    RegexOptions.IgnoreCase);
            }

            try
            {
                var dt = new DataTable();
                object result = dt.Compute(working, "");
                return result.ToString() ?? "";
            }
            catch
            {
                throw new StoredProgramException($"Cannot evaluate expression: {exp}");
            }
        }
    }
}
