using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    public class IfUnrestricted : Command
    {
        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            try { base.Compile(); } catch { }
        }

        public override void Execute()
        {
            if (this.Program is AppStoredProgram appProg)
            {
                // FIX FOR CS0019: Safely check the string, and if null, join the string[] array!
                string condStr = this.ParameterList;
                if (string.IsNullOrEmpty(condStr) && this.Parameters != null)
                {
                    condStr = string.Join(" ", this.Parameters);
                }

                bool condition = appProg.EvaluateCondition(condStr);

                // --- DEBUG LOG: The evaluation ---
                Debug.WriteLine($"[IF-DEBUG] Evaluated '{condStr}' -> {condition}");

                if (!condition)
                {
                    Debug.WriteLine($"[IF-DEBUG] Condition is False. Starting jump scan from index {appProg.Counter}...");
                    int targetIndex = FindNextJump(appProg.Counter, appProg.Commands);
                    Debug.WriteLine($"[IF-DEBUG] Decided to jump to index {targetIndex}.");
                    appProg.Counter = targetIndex;
                }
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

                // --- DEBUG LOG: Every line it scans ---
                Debug.WriteLine($"  [SCAN Index {i}] Saw Command: '{cmd.GetType().Name}'. isIf:{isIf}, isElse:{isElse}, isEnd:{isEnd}");

                if (isIf)
                {
                    depth++;
                    Debug.WriteLine($"    -> Nested If found. Depth increased to {depth}");
                }
                else if (isEnd)
                {
                    depth--;
                    Debug.WriteLine($"    -> EndIf found. Depth decreased to {depth}");
                    if (depth == 0)
                    {
                        Debug.WriteLine($"    -> Depth is 0! Returning matching EndIf at index {i + 1}");
                        return i + 1;
                    }
                }
                else if (isElse && depth == 1)
                {
                    Debug.WriteLine($"    -> Matching Else found! Returning index {i + 1}");
                    return i + 1;
                }
            }

            Debug.WriteLine($"[IF-DEBUG] WARNING: Reached end of program without finding a match! Returning {commands.Count}");
            return commands.Count;
        }
    }
}