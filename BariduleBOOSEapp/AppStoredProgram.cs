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

        // Cache Evaluation constructor found via reflection
        private static ConstructorInfo _evalCtorStringInt;
        private static ConstructorInfo _evalCtorStringDouble;
        private static ConstructorInfo _evalCtorString;
        private static bool _evalCtorSearched = false;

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

        /// <summary>
        /// Overrides BOOSE's GetVariable so poke/peek can find our arrays.
        /// Creates an Evaluation wrapping the value from our _vars dictionary.
        /// </summary>
        public override Evaluation GetVariable(string varName)
        {
            varName = (varName ?? "").Trim();

            if (_vars.TryGetValue(varName, out object val))
            {
                Evaluation eval = TryCreateEvaluation(varName, val);
                if (eval != null) return eval;
            }

            // Fall back to BOOSE's own lookup
            try { return base.GetVariable(varName); } catch { return null; }
        }

        /// <summary>
        /// Also override the int-index version — BOOSE may use either.
        /// </summary>
        public override Evaluation GetVariable(int index)
        {
            try { return base.GetVariable(index); } catch { return null; }
        }

        /// <summary>
        /// Creates an Evaluation object wrapping our variable value.
        /// Tries constructors via reflection, caching the results.
        /// </summary>
        private static Evaluation TryCreateEvaluation(string name, object val)
        {
            if (!_evalCtorSearched)
            {
                BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
                Type et = typeof(Evaluation);
                _evalCtorStringInt = et.GetConstructor(f, null, new[] { typeof(string), typeof(int) }, null);
                _evalCtorStringDouble = et.GetConstructor(f, null, new[] { typeof(string), typeof(double) }, null);
                _evalCtorString = et.GetConstructor(f, null, new[] { typeof(string) }, null);

                Debug.WriteLine($"Eval ctors: (string,int)={_evalCtorStringInt != null} " +
                                $"(string,double)={_evalCtorStringDouble != null} " +
                                $"(string)={_evalCtorString != null}");
                _evalCtorSearched = true;
            }

            try
            {
                // For int values
                if (val is int iv && _evalCtorStringInt != null)
                    return (Evaluation)_evalCtorStringInt.Invoke(new object[] { name, iv });

                // For double values
                if (val is double dv && _evalCtorStringDouble != null)
                    return (Evaluation)_evalCtorStringDouble.Invoke(new object[] { name, dv });

                // For arrays — create with a 0 value and set the array via reflection
                if ((val is int[] || val is double[]) && _evalCtorString != null)
                {
                    var eval = (Evaluation)_evalCtorString.Invoke(new object[] { name });
                    // Try to set the array value via reflection
                    Type et = typeof(Evaluation);
                    BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
                    foreach (var field in et.GetFields(f))
                    {
                        if (field.FieldType == val.GetType())
                        {
                            field.SetValue(eval, val);
                            break;
                        }
                    }
                    return eval;
                }

                // Fallback — int ctor with 0
                if (_evalCtorStringInt != null)
                    return (Evaluation)_evalCtorStringInt.Invoke(new object[] { name, 0 });

                // Last resort — string-only ctor
                if (_evalCtorString != null)
                    return (Evaluation)_evalCtorString.Invoke(new object[] { name });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"TryCreateEvaluation failed for '{name}': {ex.Message}");
            }

            return null;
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
            if (double.TryParse(token, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double dlit))
                return (int)Math.Round(dlit);
            if (VariableExists(token))
            {
                string val = GetVarValue(token);
                if (int.TryParse(val, out int vi)) return vi;
                if (double.TryParse(val, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double vd))
                    return (int)Math.Round(vd);
            }
            if (IsExpression(token))
            {
                string res = EvaluateExpression(token);
                if (int.TryParse(res, out int ei)) return ei;
                if (double.TryParse(res, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double ed))
                    return (int)Math.Round(ed);
            }
            throw new StoredProgramException($"Cannot resolve '{token}' as an integer.");
        }

        public double ResolveDouble(string token)
        {
            token = token?.Trim() ?? "";
            if (double.TryParse(token, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double lit)) return lit;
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

        // ── Add ───────────────────────────────────────────────────────────────
        public new void Add(ICommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            ProgramLookup[command] = this;
            try { base.Add(command); } catch { }
            _commands.Add(command);
        }

        public static AppStoredProgram GetFor(ICommand command)
        {
            if (ProgramLookup.TryGetValue(command, out var prog)) return prog;
            if (command is Command c && c.Program is AppStoredProgram p) return p;
            return null;
        }

        // ── Run ──────────────────────────────────────────────────────────────
        public override void Run()
        {
            var fromBase = LoadCommandsFromBase();
            if (fromBase.Count > 0)
            {
                _commands.Clear();
                foreach (var cmd in fromBase)
                {
                    ProgramLookup[cmd] = this;
                    _commands.Add(cmd);
                }
            }

            if (_commands.Count == 0)
                throw new StoredProgramException("No commands found. Check your script.");

            Counter = 0;
            while (Counter < _commands.Count)
            {
                int idx = Counter;
                Counter++;
                _commands[idx].Execute();
            }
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
                        if (val == null) continue;
                        if (val is ArrayList al && al.Count > 0 && al[0] is ICommand)
                        {
                            foreach (object item in al)
                                if (item is ICommand cmd) result.Add(cmd);
                            return result;
                        }
                        if (val is IEnumerable<ICommand> seq)
                        {
                            result.AddRange(seq);
                            if (result.Count > 0) return result;
                        }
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