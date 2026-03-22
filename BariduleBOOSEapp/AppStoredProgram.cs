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
    /// This class replaces BOOSE's restricted StoredProgram with my own unrestricted version.
    /// I use it to manage variables, method addresses, execution flow, and expression evaluation
    /// in a more flexible way than the default BOOSE implementation allows.
    /// </summary>
    public class AppStoredProgram : StoredProgram, IVariableStore, IExecutionContext
    {
        /// <summary>
        /// I use this lookup so I can map each command back to the AppStoredProgram instance it belongs to.
        /// This helps when commands need access to the correct execution context.
        /// </summary>
        internal static readonly Dictionary<ICommand, AppStoredProgram> ProgramLookup = new();

        /// <summary>
        /// This stores my own custom list of commands in the order they are added.
        /// </summary>
        private readonly List<ICommand> _commands = new();

        /// <summary>
        /// This exposes the command list as a read-only collection.
        /// </summary>
        public IReadOnlyList<ICommand> Commands => _commands.AsReadOnly();

        /// <summary>
        /// I use this counter to track the current command position during execution.
        /// </summary>
        public int Counter { get; set; }

        /// <summary>
        /// This dictionary stores variable names and their values.
        /// I made it case-insensitive so variable access is more flexible.
        /// </summary>
        internal readonly Dictionary<string, object> _vars =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// This stores method names and the command index where each method starts.
        /// </summary>
        private readonly Dictionary<string, int> _methodTable =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// I use this stack to store return addresses when methods are called.
        /// </summary>
        private readonly Stack<int> _callStack = new();

        /// <summary>
        /// This stores the canvas instance being used by the program.
        /// </summary>
        internal readonly ICanvas _myCanvas;

        /// <summary>
        /// I cache Evaluation objects here so that assignments made through BOOSE
        /// stay synchronised with my unrestricted variable store.
        /// </summary>
        private readonly Dictionary<string, Evaluation> _evalCache = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// This constructor sets up the stored program with the canvas it will use.
        /// </summary>
        /// <param name="canvas">The drawing canvas used by the program.</param>
        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
            _myCanvas = canvas;
        }

        // ── IExecutionContext (Methods & Control Flow) 

        /// <summary>
        /// I register a method name with the index where that method starts in the command list.
        /// </summary>
        /// <param name="name">The method name.</param>
        /// <param name="startIndex">The index where the method begins.</param>
        public void RegisterMethod(string name, int startIndex)
            => _methodTable[name.ToLowerInvariant()] = startIndex;

        /// <summary>
        /// I use this to get the starting index of a registered method.
        /// If the method does not exist, I return -1.
        /// </summary>
        /// <param name="name">The method name to look up.</param>
        /// <returns>The command index of the method, or -1 if not found.</returns>
        public int GetMethodIndex(string name)
            => _methodTable.TryGetValue(name.ToLowerInvariant(), out int idx) ? idx : -1;

        /// <summary>
        /// I push the return address onto the call stack before jumping into a method.
        /// </summary>
        /// <param name="returnAddress">The index to return to after the method finishes.</param>
        public void PushCallStack(int returnAddress) => _callStack.Push(returnAddress);

        /// <summary>
        /// I pop the most recent return address off the call stack when a method completes.
        /// </summary>
        /// <returns>The return address from the top of the stack.</returns>
        public int PopCallStack()
        {
            // I check first to avoid trying to pop from an empty stack.
            if (_callStack.Count == 0)
                throw new StoredProgramException("Call stack underflow.");
            return _callStack.Pop();
        }

        // ── IVariableStore (Unrestricted Memory Management) ──────────────────

        /// <summary>
        /// I override BOOSE's variable existence check so it always returns true.
        /// This bypasses BOOSE's strict compile-time validation and lets my unrestricted
        /// program handle variables more flexibly.
        /// </summary>
        /// <param name="name">The variable name being checked.</param>
        /// <returns>Always returns true.</returns>
        public override bool VariableExists(string name)
        {
            // I deliberately bypass BOOSE's strict existence checks here.
            // This prevents compile-time errors for variables that may only be assigned later.
            return true;
        }

        /// <summary>
        /// I use this to get the string value of a variable from my unrestricted store.
        /// If the variable has not been set yet, I safely return "0".
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <returns>The variable value converted to a string.</returns>
        public override string GetVarValue(string name)
        {
            name = (name ?? "").Trim();

            if (!_vars.TryGetValue(name, out object val))
            {
                // If the variable has not been assigned yet, I return "0" safely
                // instead of letting the program crash.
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

        /// <summary>
        /// I use this to get an Evaluation object for a variable name.
        /// This method keeps BOOSE's command system and my variable store in sync.
        /// </summary>
        /// <param name="varName">The name of the variable.</param>
        /// <returns>An Evaluation object for the variable, or null if it cannot be created.</returns>
        public override Evaluation GetVariable(string varName)
        {
            varName = (varName ?? "").Trim();

            // First I check whether I already have a cached Evaluation object for this variable.
            // Reusing it helps keep value updates consistent.
            if (_evalCache.TryGetValue(varName, out Evaluation cached))
                return cached;

            // If the variable has not been executed or assigned yet,
            // I default it to 0 so the system can still work safely.
            object val = _vars.ContainsKey(varName) ? _vars[varName] : 0;
            Evaluation eval = TryCreateEvaluation(varName, val);

            if (eval != null)
            {
                _evalCache[varName] = eval;
                return eval;
            }

            // If my custom creation does not work, I fall back to BOOSE's base method.
            try { return base.GetVariable(varName); } catch { return null; }
        }

        /// <summary>
        /// I override the indexed version of GetVariable and simply fall back to BOOSE where possible.
        /// </summary>
        /// <param name="index">The variable index.</param>
        /// <returns>The Evaluation object at that index, or null if unavailable.</returns>
        public override Evaluation GetVariable(int index)
        {
            try { return base.GetVariable(index); } catch { return null; }
        }

        /// <summary>
        /// This helper method creates the correct BOOSE Evaluation subtype based on the value type.
        /// For example, it creates Int, Real, Boolean, or Array where appropriate.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <param name="val">The variable value.</param>
        /// <returns>An Evaluation object that matches the variable type.</returns>
        private static Evaluation TryCreateEvaluation(string name, object val)
        {
            Evaluation eval = null;

            // Here I map my stored value to the most suitable BOOSE Evaluation subclass.
            // This helps BOOSE's compiler and type system recognise the variable correctly.
            Type targetType = typeof(BOOSE.Int); // Default to Int
            if (val is double) targetType = typeof(BOOSE.Real);
            else if (val is bool) targetType = typeof(BOOSE.Boolean);
            else if (val is int[] || val is double[]) targetType = typeof(BOOSE.Array);

            try
            {
                // First I try BOOSE's usual constructor pattern, such as new Int("height").
                eval = (Evaluation)Activator.CreateInstance(targetType, new object[] { name });
            }
            catch
            {
                try
                {
                    // If that fails, I try using the parameterless constructor instead.
                    eval = (Evaluation)Activator.CreateInstance(targetType);
                }
                catch { }
            }

            // If no specific subtype can be created, I fall back to the base Evaluation class.
            if (eval == null)
            {
                try { eval = (Evaluation)Activator.CreateInstance(typeof(Evaluation), new object[] { name }); } catch { }
            }

            if (eval != null)
            {
                // Once I have the object, I use reflection to force its internal name and value
                // to match my unrestricted variable store.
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

        /// <summary>
        /// I use this method to add a variable into my unrestricted variable store.
        /// It also caches the Evaluation object directly.
        /// </summary>
        /// <param name="variable">The Evaluation object representing the variable.</param>
        public override void AddVariable(Evaluation variable)
        {
            if (variable == null) throw new ArgumentNullException(nameof(variable));
            string name = (variable.VarName ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");

            _vars[name] = variable.Value;
            _evalCache[name] = variable; // I cache the evaluation object so future lookups use the same instance.
        }

        /// <summary>
        /// I use this helper method to store or update a variable value directly in my custom variable store.
        /// It also keeps the cached Evaluation object updated where one already exists.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <param name="value">The value to assign.</param>
        public void SetVar(string name, object value)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) throw new StoredProgramException("Variable name cannot be empty.");
            _vars[name] = value;

            // If this variable already has a cached Evaluation object,
            // I update its Value property too so both stores stay in sync.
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

        // ── Advanced Expression Evaluator 

        /// <summary>
        /// I use this method to resolve a token into an integer.
        /// The token can be a literal value or an expression.
        /// </summary>
        /// <param name="token">The token to resolve.</param>
        /// <returns>The resolved integer value.</returns>
        public int ResolveInt(string token)
        {
            token = token?.Trim() ?? "";

            // If the token is already a valid integer literal, I return it immediately.
            if (int.TryParse(token, out int lit)) return lit;

            // Otherwise I evaluate it as an expression first.
            string val = EvaluateExpression(token);
            if (double.TryParse(val, out double result)) return (int)Math.Round(result);

            throw new StoredProgramException($"Cannot resolve '{token}' as an integer.");
        }

        /// <summary>
        /// I use this method to resolve a token into a double value.
        /// </summary>
        /// <param name="token">The token to resolve.</param>
        /// <returns>The resolved double value.</returns>
        public double ResolveDouble(string token)
        {
            token = token?.Trim() ?? "";

            // If the token is already a valid double literal, I return it directly.
            if (double.TryParse(token, out double lit)) return lit;

            // Otherwise I evaluate the token as an expression.
            string val = EvaluateExpression(token);
            if (double.TryParse(val, out double result)) return result;

            throw new StoredProgramException($"Cannot resolve '{token}' as a double.");
        }

        /// <summary>
        /// I use this to evaluate a condition and convert the result into a boolean value.
        /// </summary>
        /// <param name="conditionText">The condition expression to evaluate.</param>
        /// <returns>True or false depending on the result.</returns>
        public bool EvaluateCondition(string conditionText)
        {
            string result = EvaluateExpression(conditionText);

            // I first try to parse the result as a boolean.
            if (bool.TryParse(result, out bool b)) return b;

            // If that does not work, I treat non-zero numeric values as true.
            if (double.TryParse(result, out double d)) return d != 0;

            return false;
        }

        /// <summary>
        /// I override this to check whether the supplied text looks like an expression.
        /// </summary>
        /// <param name="expression">The text to check.</param>
        /// <returns>True if the text contains expression operators; otherwise false.</returns>
        public override bool IsExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return false;
            string e = expression.Trim();

            // I check for arithmetic, comparison, assignment, and logical operators.
            return e.Contains("+") || e.Contains("-") || e.Contains("*") || e.Contains("/") ||
                   e.Contains("<") || e.Contains(">") || e.Contains("=") ||
                   e.Contains("&&") || e.Contains("||") || e.Contains("!");
        }

        /// <summary>
        /// I route BOOSE's string-based expression evaluation through my unrestricted evaluator.
        /// </summary>
        /// <param name="exp">The expression to evaluate.</param>
        /// <returns>The evaluated result as a string.</returns>
        public override string EvaluateExpressionWithString(string exp) => EvaluateExpression(exp);

        /// <summary>
        /// This is my main expression evaluator.
        /// I use it to process arithmetic, comparisons, conditions, and simple string concatenation.
        /// </summary>
        /// <param name="exp">The expression to evaluate.</param>
        /// <returns>The result of the evaluated expression as a string.</returns>
        public override string EvaluateExpression(string exp)
        {
            if (string.IsNullOrWhiteSpace(exp)) return "";
            string working = exp.Trim();

            // First I synchronise any changes BOOSE may have made through cached Evaluation objects
            // back into my unrestricted variable store.
            foreach (var kvp in _evalCache)
            {
                try
                {
                    if (kvp.Value == null) continue;

                    object evalVal = kvp.Value.Value;
                    if (evalVal == null) continue;

                    // If BOOSE updated a value internally, I copy that update back into _vars.
                    bool isNew = !_vars.ContainsKey(kvp.Key);
                    if (isNew || !_vars[kvp.Key].Equals(evalVal))
                    {
                        _vars[kvp.Key] = evalVal;
                    }
                }
                catch { }
            }

            // Sometimes control keywords can get glued to the front of the expression,
            // so I strip them out before evaluating.
            working = Regex.Replace(working, @"^(while|if|write|poke|peek)\b", "", RegexOptions.IgnoreCase).Trim();

            // Next I replace variable names with their actual values.
            // I sort by descending key length first to avoid shorter variable names
            // replacing parts of longer ones.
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

            // Here I translate C-style logical operators into forms that DataTable.Compute can understand.
            working = working.Replace("&&", " AND ").Replace("||", " OR ");

            // If the expression contains quotation marks, I treat it as string concatenation.
            // In that case I split on + and join the string parts together.
            if (working.Contains("\""))
            {
                string[] parts = working.Split('+');
                string stringResult = "";
                foreach (string part in parts) stringResult += part.Trim().Trim('"');
                return stringResult;
            }

            // Finally I try to compute the processed expression.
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

        // ── Build & Execution Logic 

        /// <summary>
        /// I override Add so BOOSE uses my custom command storage instead of relying only on its own internal memory.
        /// This method also returns the index of the newly added command.
        /// </summary>
        /// <param name="command">The command to add.</param>
        /// <returns>The index of the command in my custom list.</returns>
        public override int Add(Command command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));

            // I log the add operation for debugging so I can track what is being stored.
            Debug.WriteLine($"[STORE-DEBUG] Intercepted Add for: {command.GetType().Name}");
            ProgramLookup[command] = this;

            try
            {
                // I still try to let BOOSE store it too in case that succeeds.
                base.Add(command);
            }
            catch
            {
                // If BOOSE rejects it, I keep going because my own storage is the main one I rely on.
                Debug.WriteLine($"[STORE-DEBUG] Base BOOSE rejected {command.GetType().Name}! But we saved it anyway.");
            }

            _commands.Add(command);
            Debug.WriteLine($"[STORE-DEBUG] Successfully added. Total commands in memory: {_commands.Count}");

            // I return the position of the newly added command.
            return _commands.Count - 1;
        }

        /// <summary>
        /// I use this helper to get the AppStoredProgram instance associated with a command.
        /// </summary>
        /// <param name="command">The command to look up.</param>
        /// <returns>The matching AppStoredProgram instance, or null if not found.</returns>
        public static AppStoredProgram GetFor(ICommand command)
        {
            if (ProgramLookup.TryGetValue(command, out var prog)) return prog;
            if (command is Command c && c.Program is AppStoredProgram p) return p;
            return null;
        }

        /// <summary>
        /// This method runs the stored program by executing commands one at a time in sequence.
        /// </summary>
        public override void Run()
        {
            Debug.WriteLine($"\n[STORE-DEBUG] --- RUN CALLED ---");
            Debug.WriteLine($"[STORE-DEBUG] Custom memory has {_commands.Count} commands ready.");

            // I never clear _commands here because doing that would risk losing important commands,
            // especially end commands needed for control flow.
            if (_commands.Count == 0)
            {
                Debug.WriteLine("[STORE-DEBUG] Custom memory empty! Attempting rescue from base...");
                var fromBase = LoadCommandsFromBase();
                foreach (var cmd in fromBase)
                {
                    ProgramLookup[cmd] = this;
                    _commands.Add(cmd);
                }
            }

            if (_commands.Count == 0)
                throw new StoredProgramException("No commands found. Please ensure you clicked 'Run' after entering code.");

            Counter = 0;
            Debug.WriteLine($"[STORE-DEBUG] Starting execution loop...");

            // I execute commands in order, using Counter to keep track of the current position.
            while (Counter < _commands.Count)
            {
                int idx = Counter;
                Counter++;
                Debug.WriteLine($"[STORE-DEBUG] Executing index {idx}: {_commands[idx].GetType().Name}");
                _commands[idx].Execute();
            }

            Debug.WriteLine($"[STORE-DEBUG] --- EXECUTION FINISHED ---\n");
        }

        /// <summary>
        /// I use this helper method to recover commands from BOOSE's base StoredProgram through reflection
        /// if my custom list is ever empty unexpectedly.
        /// </summary>
        /// <returns>A list of commands recovered from the base class.</returns>
        private List<ICommand> LoadCommandsFromBase()
        {
            var result = new List<ICommand>();
            BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
            Type searchType = typeof(StoredProgram);

            // I walk up the inheritance chain and inspect fields until I find one that looks like
            // BOOSE's internal command list.
            while (searchType != null && searchType != typeof(object))
            {
                foreach (FieldInfo field in searchType.GetFields(flags))
                {
                    try
                    {
                        object val = field.GetValue(this);
                        if (val is IList list && list.Count > 0 && list[0] is ICommand)
                        {
                            foreach (object item in list)
                                if (item is ICommand cmd) result.Add(cmd);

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