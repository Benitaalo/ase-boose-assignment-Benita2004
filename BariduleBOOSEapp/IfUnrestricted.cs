using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements an IF conditional block for BOOSE scripts.
    /// Supports if/endif and if/else/endif syntax.
    /// </summary>
    public class IfUnrestricted : Command, IAppCommand
    {
        // Internal so unit tests can inject via reflection
        internal string _conditionText = "";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            try { base.Compile(); } catch { }
        }

        public override void Execute()
        {
            // Use this.Program first — guaranteed to be the running instance
            AppStoredProgram appProg = this.Program as AppStoredProgram
                                   ?? AppStoredProgram.GetFor(this);
            if (appProg == null)
                throw new CommandException("IfUnrestricted requires AppStoredProgram.");

            // Build condition string
            string condStr = this.ParameterList;
            if (string.IsNullOrEmpty(condStr) && this.Parameters != null)
                condStr = string.Join(" ", this.Parameters);
            if (string.IsNullOrEmpty(condStr) && !string.IsNullOrEmpty(_conditionText))
                condStr = _conditionText;

            bool condition = appProg.EvaluateCondition(condStr);
            Debug.WriteLine($"[IF-DEBUG] Evaluated '{condStr}' -> {condition}");

            if (!condition)
            {
                Debug.WriteLine($"[IF-DEBUG] Condition is False. Scanning from index {appProg.Counter}...");
                int targetIndex = FindNextJump(appProg.Counter, appProg.Commands);
                Debug.WriteLine($"[IF-DEBUG] Jumping to index {targetIndex}.");
                appProg.Counter = targetIndex;
            }
        }

        private int FindNextJump(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                var cmd = commands[i];
                string typeName = cmd.GetType().Name.ToLower();

                bool isIf = cmd is BOOSE.If || (typeName.Contains("if") && !typeName.Contains("endif"));
                bool isEnd = cmd is BOOSE.End || typeName.Contains("endif") || typeName == "end";
                bool isElse = cmd is BOOSE.Else || typeName.Contains("else");

                Debug.WriteLine($"  [SCAN Index {i}] '{cmd.GetType().Name}'. isIf:{isIf}, isElse:{isElse}, isEnd:{isEnd}");

                if (isIf)
                {
                    depth++;
                }
                else if (isEnd)
                {
                    depth--;
                    if (depth == 0)
                    {
                        Debug.WriteLine($"    -> EndIf at {i}, jumping to {i + 1}");
                        return i + 1;
                    }
                }
                else if (isElse && depth == 1)
                {
                    Debug.WriteLine($"    -> Else at {i}, jumping to {i + 1}");
                    return i + 1;
                }
            }
            return commands.Count;
        }
    }
}