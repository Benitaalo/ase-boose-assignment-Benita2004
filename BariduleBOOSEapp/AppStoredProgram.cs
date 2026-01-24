using BOOSE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Custom StoredProgram that extends BOOSE.StoredProgram but uses my own variable dictionary.
    /// This is to avoid the variable limits in the BOOSE DLL while still working with BOOSE Parser.
    /// </summary>
    public class AppStoredProgram : StoredProgram
    {
        /// <summary>
        /// Local variable store (name -> value). Case-insensitive to match BOOSE style.
        /// </summary>
        private readonly Dictionary<string, object> _vars =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Creates a program that can run commands on the given canvas.
        /// </summary>
        /// <param name="canvas">Canvas used for drawing commands.</param>
        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
        }

        /// <summary>
        /// Checks if a variable exists in my dictionary.
        /// This overrides BOOSE's restricted variable check.
        /// </summary>
        /// <param name="name">Variable name.</param>
        /// <returns>True if variable exists.</returns>
        public override bool VariableExists(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return _vars.ContainsKey(name.Trim());
        }

        /// <summary>
        /// Gets a variable value as a string (BOOSE often expects string values during evaluation).
        /// This overrides BOOSE's restricted variable fetching.
        /// </summary>
        /// <param name="name">Variable name.</param>
        /// <returns>Value converted to string.</returns>
        public override string GetVarValue(string name)
        {
            name = (name ?? string.Empty).Trim();

            if (!VariableExists(name))
                throw new StoredProgramException($"Variable '{name}' does not exist.");

            object value = _vars[name];

            if (value is int i) return i.ToString();
            if (value is double d) return d.ToString();
            if (value is bool b) return b.ToString();
            if (value is int[] ia) return string.Join(",", ia);
            if (value is double[] da) return string.Join(",", da);

            return value?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Adds a BOOSE Evaluation variable into my dictionary.
        /// Keeping this means existing BOOSE commands that create variables still work.
        /// </summary>
        /// <param name="variable">BOOSE Evaluation object representing a variable.</param>
        public override void AddVariable(Evaluation variable)
        {
            if (variable == null) throw new ArgumentNullException(nameof(variable));

            string name = (variable.VarName ?? string.Empty).Trim();
            if (name.Length == 0)
                throw new StoredProgramException("Variable name cannot be empty.");

            _vars[name] = variable.Value;
        }

        /// <summary>
        /// Updates/sets a variable directly (helper for my own commands).
        /// </summary>
        /// <param name="name">Variable name.</param>
        /// <param name="value">Value to store.</param>
        public void SetVar(string name, object value)
        {
            name = (name ?? string.Empty).Trim();
            if (name.Length == 0)
                throw new StoredProgramException("Variable name cannot be empty.");

            _vars[name] = value;
        }

        /// <summary>
        /// Basic check for whether a string looks like a maths/comparison expression.
        /// </summary>
        /// <param name="expression">Text to check.</param>
        /// <returns>True if it looks like an expression.</returns>
        public override  bool IsExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return false;

            string exp = expression.Trim();

            return exp.Contains("+") || exp.Contains("-") || exp.Contains("*") || exp.Contains("/") ||
                   exp.Contains("<") || exp.Contains(">") || exp.Contains("=") ||
                   exp.Contains("(") || exp.Contains(")");
        }

        /// <summary>
        /// Evaluates an expression by replacing variable names with values,
        /// then using DataTable.Compute to calculate the result.
        /// </summary>
        /// <param name="exp">Expression text, e.g. "control &lt; 10".</param>
        /// <returns>Result as string.</returns>
        public override string EvaluateExpression(string exp)
        {
            if (string.IsNullOrWhiteSpace(exp))
                throw new StoredProgramException("Expression is empty.");

            string working = exp.Trim();

            foreach (var kv in _vars)
            {
                string name = kv.Key;
                object val = kv.Value;

                string replaceWith;

                if (val is int i) replaceWith = i.ToString();
                else if (val is double d) replaceWith = d.ToString();
                else if (val is bool b) replaceWith = b ? "True" : "False";
                else if (val is string s) replaceWith = s;
                else
                    throw new StoredProgramException(
                        $"Variable '{name}' cannot be used inside an expression.");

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
                return result?.ToString() ?? string.Empty;
            }
            catch
            {
                throw new StoredProgramException($"Cannot evaluate expression: {exp}");
            }
        }
    }
}
