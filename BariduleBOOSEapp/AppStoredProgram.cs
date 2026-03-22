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
    /// Manages variable storage, method addresses, and advanced expression evaluation.
    /// </summary>
    public class AppStoredProgram : StoredProgram, IVariableStore, IExecutionContext
    {
        internal static readonly Dictionary<ICommand, AppStoredProgram> ProgramLookup = new();

        private readonly List<ICommand> _commands = new();
        public IReadOnlyList<ICommand> Commands => _commands.AsReadOnly();
        public int Counter { get; set; }

        internal readonly Dictionary<string, object> _vars =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _methodTable =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Stack<int> _callStack = new();
        internal readonly ICanvas _myCanvas;

        // Cache Evaluation instances to sync assignments between BOOSE and our unrestricted store
        private readonly Dictionary<string, Evaluation> _evalCache = new(StringComparer.OrdinalIgnoreCase);

        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
            _myCanvas = canvas;
        }

        // ── IExecutionContext (Methods & Control Flow) ───────────────────────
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

        // ── IVariableStore (Unrestricted Memory Management) ──────────────────
        public override bool VariableExists(string name)
        {
            // Bypass BOOSE's strict compile-time existence checks.
            // This prevents "Use of undefined variableheight" errors during the Compile phase.
            return true;
        }

        public override string GetVarValue(string name)
        {
            name = (name ?? "").Trim();

            if (!_vars.TryGetValue(name, out object val))
            {
                // BULLETPROOF FIX: If the variable hasn't been set yet (e.g. divMethod was never called),
                // return "0" safely instead of crashing the entire program with a KeyNotFoundException!
                return "0";
            }

            return val switch
            {
                int i => i.ToString(),
                double d => d.ToString(),
                bool b => b.ToString(),
                int[] ia => string.Join(",", ia),
                double[] da => string.Join(",", da),
                object o => o?.ToString() ?? ""
            };
        }

        public override Evaluation GetVariable(string varName)
        {
            varName = (varName ?? "").Trim();

            // Return cached instance so BOOSE commands mutate the same object
            if (_evalCache.TryGetValue(varName, out Evaluation cached))
                return cached;

            // Default to 0 (int) if it hasn't been executed yet
            object val = _vars.ContainsKey(varName) ? _vars[varName] : 0;
            Evaluation eval = TryCreateEvaluation(varName, val);

            if (eval != null)
            {
                _evalCache[varName] = eval;
                return eval;
            }

            try { return base.GetVariable(varName); } catch { return null; }
        }

        public override Evaluation GetVariable(int index)
        {
            try { return base.GetVariable(index); } catch { return null; }
        }

        private static Evaluation TryCreateEvaluation(string name, object val)
        {
            Evaluation eval = null;

            // Map our value to the exact BOOSE subclass to satisfy the compiler's strict type-checker
            Type targetType = typeof(BOOSE.Int); // Default to Int
            if (val is double) targetType = typeof(BOOSE.Real);
            else if (val is bool) targetType = typeof(BOOSE.Boolean);
            else if (val is int[] || val is double[]) targetType = typeof(BOOSE.Array);

            try
            {
                // Attempt standard BOOSE constructor: e.g., new Int("height")
                eval = (Evaluation)Activator.CreateInstance(targetType, new object[] { name });
            }
            catch
            {
                try
                {
                    // Fallback to parameterless constructor
                    eval = (Evaluation)Activator.CreateInstance(targetType);
                }
                catch { }
            }

            // Absolute fallback to base Evaluation
            if (eval == null)
            {
                try { eval = (Evaluation)Activator.CreateInstance(typeof(Evaluation), new object[] { name }); } catch { }
            }

            if (eval != null)
            {
                // Force properties and fields to sync via reflection
                try
                {
                    var propName = typeof(Evaluation).GetProperty("VarName", BindingFlags.Public | BindingFlags.Instance);
                    if (propName != null && propName.CanWrite) propName.SetValue(eval, name);

                    var fieldName = typeof(Evaluation).GetField("varName", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (fieldName != null) fieldName.SetValue(eval, name);

                    var propVal = typeof(Evaluation).GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
                    if (propVal != null && propVal.CanWrite) propVal.SetValue(eval, val);
                }
                catch { }
            }

            return eval;
        }

        public override void AddVariable(Evaluation variable)
        {
            if (variable == null) throw new ArgumentNullException(nameof(variable));
            string name = (variable.VarName ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");

            _vars[name] = variable.Value;
            _evalCache[name] = variable; // Cache it directly
        }

        public void SetVar(string name, object value)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");
            _vars[name] = value;

            // Sync forward to the cache
            if (_evalCache.TryGetValue(name, out Evaluation eval))
            {
                try
                {
                    var prop = typeof(Evaluation).GetProperty("Value");
                    if (prop != null && prop.CanWrite) prop.SetValue(eval, value);
                }
                catch { }
            }
        }

        // ── Advanced Expression Evaluator ────────────────────────────────────

        public int ResolveInt(string token)
        {
            token = token?.Trim() ?? "";
            if (int.TryParse(token, out int lit)) return lit;
            string val = EvaluateExpression(token);
            if (double.TryParse(val, out double result)) return (int)Math.Round(result);
            throw new StoredProgramException($"Cannot resolve '{token}' as an integer.");
        }

        public double ResolveDouble(string token)
        {
            token = token?.Trim() ?? "";
            if (double.TryParse(token, out double lit)) return lit;
            string val = EvaluateExpression(token);
            if (double.TryParse(val, out double result)) return result;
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
                   e.Contains("&&") || e.Contains("||") || e.Contains("!");
        }

        public override string EvaluateExpressionWithString(string exp) => EvaluateExpression(exp);

        public override string EvaluateExpression(string exp)
        {
            if (string.IsNullOrWhiteSpace(exp)) return "";
            string working = exp.Trim();

            // 0. Sync mutations from BOOSE's internal Assignment commands back to _vars
            foreach (var kvp in _evalCache)
            {
                try
                {
                    if (kvp.Value == null) continue;

                    object evalVal = kvp.Value.Value;
                    if (evalVal == null) continue;

                    // If BOOSE's assignment command changed the value, harvest it back!
                    bool isNew = !_vars.ContainsKey(kvp.Key);
                    if (isNew || !_vars[kvp.Key].Equals(evalVal))
                    {
                        _vars[kvp.Key] = evalVal;
                    }
                }
                catch { }
            }

            // 1. Manually strip logic keywords if they got glued to the expression
            working = Regex.Replace(working, @"^(while|if|write|poke|peek)\b", "", RegexOptions.IgnoreCase).Trim();

            // 2. Swap Variables for Values
            var sortedVars = _vars.Keys.OrderByDescending(k => k.Length);
            foreach (var key in sortedVars)
            {
                string replaceWith = _vars[key] switch
                {
                    int i => i.ToString(),
                    double d => d.ToString(),
                    bool b => b ? "True" : "False",
                    string s => s,
                    _ => null
                };
                if (replaceWith == null) continue;

                string pattern = @"\b" + Regex.Escape(key) + @"\b";
                working = Regex.Replace(working, pattern, replaceWith, RegexOptions.IgnoreCase);
            }

            // 3. Syntax Translation
            working = working.Replace("&&", " AND ").Replace("||", " OR ");

            // 4. String Concatenation Handler
            if (working.Contains("\""))
            {
                string[] parts = working.Split('+');
                string stringResult = "";
                foreach (string part in parts) stringResult += part.Trim().Trim('"');
                return stringResult;
            }

            // 5. Computation
            try
            {
                object result = new DataTable().Compute(working, "");
                return result?.ToString() ?? "";
            }
            catch
            {
                throw new StoredProgramException($"Cannot evaluate expression: '{exp}' (Processed: '{working}')");
            }
        }

        // ── Build & Execution Logic ──────────────────────────────────────────

        // CRITICAL FIX: Must be 'override', not 'new'! This forces BOOSE to use our memory.
        // And it MUST return an int to match the StoredProgram signature.
        public override int Add(Command command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));

            Debug.WriteLine($"[STORE-DEBUG] Intercepted Add for: {command.GetType().Name}");
            ProgramLookup[command] = this;

            try { base.Add(command); }
            catch { Debug.WriteLine($"[STORE-DEBUG] Base BOOSE rejected {command.GetType().Name}! But we saved it anyway."); }

            _commands.Add(command);
            Debug.WriteLine($"[STORE-DEBUG] Successfully added. Total commands in memory: {_commands.Count}");

            return _commands.Count - 1; // Return the index of the newly added command
        }

        public static AppStoredProgram GetFor(ICommand command)
        {
            if (ProgramLookup.TryGetValue(command, out var prog)) return prog;
            if (command is Command c && c.Program is AppStoredProgram p) return p;
            return null;
        }

        public override void Run()
        {
            Debug.WriteLine($"\n[STORE-DEBUG] --- RUN CALLED ---");
            Debug.WriteLine($"[STORE-DEBUG] Custom memory has {_commands.Count} commands ready.");

            // CRITICAL FIX: NEVER clear _commands here! BOOSE base deleted our 'End' commands!
            if (_commands.Count == 0)
            {
                Debug.WriteLine("[STORE-DEBUG] Custom memory empty! Attempting rescue from base...");
                var fromBase = LoadCommandsFromBase();
                foreach (var cmd in fromBase) { ProgramLookup[cmd] = this; _commands.Add(cmd); }
            }

            if (_commands.Count == 0)
                throw new StoredProgramException("No commands found. Please ensure you clicked 'Run' after entering code.");

            Counter = 0;
            Debug.WriteLine($"[STORE-DEBUG] Starting execution loop...");

            while (Counter < _commands.Count)
            {
                int idx = Counter;
                Counter++;
                Debug.WriteLine($"[STORE-DEBUG] Executing index {idx}: {_commands[idx].GetType().Name}");
                _commands[idx].Execute();
            }

            Debug.WriteLine($"[STORE-DEBUG] --- EXECUTION FINISHED ---\n");
        }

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
                        if (val is IList list && list.Count > 0 && list[0] is ICommand)
                        {
                            foreach (object item in list) if (item is ICommand cmd) result.Add(cmd);
                            return result;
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