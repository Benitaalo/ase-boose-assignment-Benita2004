using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the ELSE branch. When reached naturally (condition was true),
    /// jumps past the matching endif to skip the else body.
    /// </summary>
    public class ElseUnrestricted : Command, IAppCommand
    {
        public override void CheckParameters(string[] parameterList) { }
        public override void Compile() { }

        public override void Execute()
        {
            // IMPORTANT: use this.Program directly — it is always the exact
            // StoredProgram instance whose Run() loop is executing.
            // GetFor() may return a different instance causing counter mismatches.
            AppStoredProgram appProg = this.Program as AppStoredProgram
                                   ?? AppStoredProgram.GetFor(this);
            if (appProg == null)
                throw new CommandException("ElseUnrestricted requires AppStoredProgram.");

            Debug.WriteLine($"[ELSE-DEBUG] Hit Else. Counter={appProg.Counter}. Scanning for EndIf...");
            int targetIndex = FindEndIf(appProg.Counter, appProg.Commands);
            Debug.WriteLine($"[ELSE-DEBUG] Jumping Counter to {targetIndex}.");
            appProg.Counter = targetIndex;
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

                if (isIf) depth++;
                else if (isEnd)
                {
                    depth--;
                    if (depth == 0)
                    {
                        Debug.WriteLine($"    -> EndIf at {i}, jumping to {i + 1}");
                        return i + 1;
                    }
                }
            }
            return commands.Count;
        }
    }
}