using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    public class ElseUnrestricted : Command
    {
        public override void CheckParameters(string[] parameterList) { }

        public override void Compile() { }

        public override void Execute()
        {
            if (this.Program is AppStoredProgram appProg)
            {
                Debug.WriteLine($"[ELSE-DEBUG] Hit an Else block naturally. Need to skip it. Starting scan from index {appProg.Counter}...");
                int targetIndex = FindEndIf(appProg.Counter, appProg.Commands);
                Debug.WriteLine($"[ELSE-DEBUG] Decided to jump to index {targetIndex}.");
                appProg.Counter = targetIndex;
            }
        }

        private int FindEndIf(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                var cmd = commands[i];
                string typeName = cmd.GetType().Name.ToLower();

                bool isIf = cmd is BOOSE.If || (typeName.Contains("if") && !typeName.Contains("endif"));
                bool isEnd = cmd is BOOSE.End || typeName.Contains("endif") || typeName == "end";

                Debug.WriteLine($"  [SCAN Index {i}] Saw Command: '{cmd.GetType().Name}'. isIf:{isIf}, isEnd:{isEnd}");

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
            }

            Debug.WriteLine($"[ELSE-DEBUG] WARNING: Reached end of program without finding a match! Returning {commands.Count}");
            return commands.Count;
        }
    }
}