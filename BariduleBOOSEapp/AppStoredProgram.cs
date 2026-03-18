using BOOSE;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Replaces BOOSE's restricted StoredProgram with a fully unrestricted version.
    ///
    /// For the APP: BOOSE's parser stores commands in its own internal ArrayList.
    ///   Run() uses reflection to find and copy that ArrayList, then executes
    ///   with our own counter so control-flow (while/for/if/call) can jump.
    ///
    /// For UNIT TESTS: commands are added directly via our Add() method.
    ///   A static ProgramLookup dictionary maps each command to its program
    ///   so Execute() can always find its AppStoredProgram.
    /// </summary>
    public class AppStoredProgram : StoredProgram, IVariableStore, IExecutionContext
    {
        // ── Static lookup for unit tests ─────────────────────────────────────
        /// <summary>Maps any ICommand to its owning AppStoredProgram.</summary>
        internal static readonly Dictionary<ICommand, AppStoredProgram> ProgramLookup = new();

        // ── Command list ─────────────────────────────────────────────────────
        private readonly List<ICommand> _commands = new();
        public IReadOnlyList<ICommand> Commands => _commands.AsReadOnly();
        public int Counter { get; set; }

        // ── Variable / method / call-stack stores ────────────────────────────
        private readonly Dictionary<string, object> _vars =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _methodTable =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Stack<int> _callStack = new();

        internal readonly ICanvas _myCanvas;

        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
            _myCanvas = canvas;
        }

        // ── IExecutionContext ────────────────────────────────────────────────
        public void RegisterMethod(string name, int startIndex)
            => _methodTable[name.ToLowerInvariant()] = startIndex;
        public int GetMethodIndex(string name)
            => _methodTable.TryGetValue(name.ToLowerInvariant(), out int idx) ? idx : -1;
        public void PushCallStack(int returnAddress) => _callStack.Push(returnAddress);
        public int PopCallStack()
        {
            if (_callStack.Count == 0)
                throw new StoredProgramException("Call stack underflow.");
            return _callStack.Pop();
        }

        // ── IVariableStore ───────────────────────────────────────────────────
        public override bool VariableExists(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return _vars.ContainsKey(name.Trim());
        }

        public override string GetVarValue(string name)
        {
            name = (name ?? "").Trim();
            if (!VariableExists(name))
                throw new StoredProgramException($"Variable '{name}' does not exist.");
            return _vars[name] switch
            {
                int i => i.ToString(),
                double d => d.ToString(),
                bool b => b.ToString(),
                int[] ia => string.Join(",", ia),
                double[] da => string.Join(",", da),
                object o => o?.ToString() ?? ""
            };
        }

        public override void AddVariable(Evaluation variable)
        {
            if (variable == null) throw new ArgumentNullException(nameof(variable));
            string name = (variable.VarName ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");
            _vars[name] = variable.Value;
        }

        public void SetVar(string name, object value)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");
            _vars[name] = value;
        }

        public int ResolveInt(string token)
        {
            token = token?.Trim() ?? "";
            if (int.TryParse(token, out int lit)) return lit;
            if (VariableExists(token)) return Convert.ToInt32(GetVarValue(token));
            if (IsExpression(token)) return Convert.ToInt32(EvaluateExpression(token));
            throw new StoredProgramException($"Cannot resolve '{token}' as an integer.");
        }

        public double ResolveDouble(string token)
        {
            token = token?.Trim() ?? "";
            if (double.TryParse(token, out double lit)) return lit;
            if (VariableExists(token)) return Convert.ToDouble(GetVarValue(token));
            if (IsExpression(token)) return Convert.ToDouble(EvaluateExpression(token));
            throw new StoredProgramException($"Cannot resolve '{token}' as a double.");
        }

        public bool EvaluateCondition(string conditionText)
        {
            string result = EvaluateExpression(conditionText);
            if (bool.TryParse(result, out bool b)) return b;
            if (double.TryParse(result, out double d)) return d != 0;
            return false;
        }

        public override bool IsExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return false;
            string e = expression.Trim();
            return e.Contains("+") || e.Contains("-") || e.Contains("*") || e.Contains("/") ||
                   e.Contains("<") || e.Contains(">") || e.Contains("=") ||
                   e.Contains("(") || e.Contains(")");
        }

        public override string EvaluateExpression(string exp)
        {
            if (string.IsNullOrWhiteSpace(exp))
                throw new StoredProgramException("Expression cannot be empty.");
            string working = exp.Trim();
            foreach (var kv in _vars)
            {
                string replaceWith = kv.Value switch
                {
                    int i => i.ToString(),
                    double d => d.ToString(),
                    bool b => b ? "True" : "False",
                    string s => s,
                    _ => throw new StoredProgramException(
                            $"Variable '{kv.Key}' cannot be used in expressions.")
                };
                working = Regex.Replace(working, $@"\b{Regex.Escape(kv.Key)}\b",
                    replaceWith, RegexOptions.IgnoreCase);
            }
            try
            {
                object result = new DataTable().Compute(working, "");
                return result?.ToString() ?? "";
            }
            catch
            {
                throw new StoredProgramException($"Cannot evaluate expression: '{exp}'");
            }
        }

        // ── Add (used by unit tests) ──────────────────────────────────────────

        /// <summary>
        /// Adds a command directly — used by unit tests.
        /// Registers in ProgramLookup so Execute() can always find its program.
        /// </summary>
        public new void Add(ICommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            ProgramLookup[command] = this;
            try { base.Add(command); } catch { }
            _commands.Add(command);
        }

        /// <summary>
        /// Lets commands retrieve their AppStoredProgram via the static lookup.
        /// Falls back to casting command.Program if not in the lookup.
        /// </summary>
        public static AppStoredProgram GetFor(ICommand command)
        {
            if (ProgramLookup.TryGetValue(command, out var prog)) return prog;
            if (command is Command c && c.Program is AppStoredProgram p) return p;
            return null;
        }

        // ── Run ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Runs the program with our own counter-based loop.
        ///
        /// APP PATH: clears _commands and reloads from BOOSE's internal ArrayList
        ///   (the parser stores commands there via base.Add which we can't intercept).
        ///   Each loaded command is registered in ProgramLookup.
        ///
        /// TEST PATH: _commands is already populated by our Add() calls.
        ///   We still reload to ensure ProgramLookup is up to date.
        /// </summary>
        public override void Run()
        {
            // Always try to load from BOOSE's ArrayList first (app path).
            // If that finds commands, use them. Otherwise use whatever is in _commands (test path).
            var fromBase = LoadCommandsFromBase();

            if (fromBase.Count > 0)
            {
                _commands.Clear();
                foreach (var cmd in fromBase)
                {
                    ProgramLookup[cmd] = this;
                    _commands.Add(cmd);
                }
                Debug.WriteLine($"APP PATH: loaded {_commands.Count} commands from BOOSE ArrayList");
            }
            else
            {
                Debug.WriteLine($"TEST PATH: using {_commands.Count} commands from direct Add()");
            }

            if (_commands.Count == 0)
                throw new StoredProgramException(
                    "No commands found. Check that your script has valid commands.");

            Counter = 0;
            while (Counter < _commands.Count)
            {
                int idx = Counter;
                Counter++;
                _commands[idx].Execute();
            }
        }

        /// <summary>
        /// Searches BOOSE's StoredProgram fields for an ArrayList containing ICommand objects.
        /// Returns the found commands, or an empty list if none found.
        /// </summary>
        private List<ICommand> LoadCommandsFromBase()
        {
            var result = new List<ICommand>();
            BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

            Type searchType = typeof(StoredProgram);
            while (searchType != null && searchType != typeof(object))
            {
                foreach (FieldInfo field in searchType.GetFields(flags))
                {
                    try
                    {
                        object val = field.GetValue(this);
                        if (val == null) continue;

                        // ArrayList containing ICommand objects
                        if (val is ArrayList al && al.Count > 0 && al[0] is ICommand)
                        {
                            foreach (object item in al)
                                if (item is ICommand cmd) result.Add(cmd);
                            Debug.WriteLine($"Found {result.Count} commands in ArrayList field '{field.Name}'");
                            return result;
                        }

                        // IEnumerable<ICommand>
                        if (val is IEnumerable<ICommand> seq)
                        {
                            result.AddRange(seq);
                            if (result.Count > 0) return result;
                        }

                        // Non-generic IEnumerable
                        if (val is IEnumerable ie && val is not string)
                        {
                            var items = ie.Cast<object>().ToList();
                            if (items.Count > 0 && items[0] is ICommand)
                            {
                                foreach (object item in items)
                                    if (item is ICommand cmd) result.Add(cmd);
                                if (result.Count > 0) return result;
                            }
                        }
                    }
                    catch { }
                }
                searchType = searchType.BaseType;
            }

            return result;
        }
    }
}