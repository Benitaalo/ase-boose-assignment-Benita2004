using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command handles if conditions in my BOOSE program.
    /// It supports both simple if/endif and if/else/endif structures.
    /// </summary>
    public class IfUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// I store the condition text here so it can be accessed or injected during testing.
        /// </summary>
        internal string _conditionText = "";

        /// <summary>
        /// I leave this empty because I handle the condition manually in Execute().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// I call the base compile method where possible,
        /// but I allow it to fail silently so my custom logic still works.
        /// </summary>
        public override void Compile()
        {
            try { base.Compile(); } catch { }
        }

        /// <summary>
        /// This method executes the if condition.
        /// If the condition is false, I skip to the next else or endif block.
        /// </summary>
        public override void Execute()
        {
            // I use this.Program first because it should always be the correct running instance
            AppStoredProgram appProg = this.Program as AppStoredProgram
                                   ?? AppStoredProgram.GetFor(this);

            if (appProg == null)
                throw new CommandException("IfUnrestricted requires AppStoredProgram.");

            // I build the condition string from available sources
            string condStr = this.ParameterList;

            // If ParameterList is empty, I try using Parameters instead
            if (string.IsNullOrEmpty(condStr) && this.Parameters != null)
                condStr = string.Join(" ", this.Parameters);

            // If still empty, I fall back to the stored condition text
            if (string.IsNullOrEmpty(condStr) && !string.IsNullOrEmpty(_conditionText))
                condStr = _conditionText;

            // I evaluate the condition using my custom expression evaluator
            bool condition = appProg.EvaluateCondition(condStr);

            Debug.WriteLine($"[IF-DEBUG] Evaluated '{condStr}' -> {condition}");

            // If the condition is false, I skip the if block
            if (!condition)
            {
                Debug.WriteLine($"[IF-DEBUG] Condition is False. Scanning from index {appProg.Counter}...");

                int targetIndex = FindNextJump(appProg.Counter, appProg.Commands);

                Debug.WriteLine($"[IF-DEBUG] Jumping to index {targetIndex}.");

                // I set the counter so execution continues at the correct location
                appProg.Counter = targetIndex;
            }
        }

        /// <summary>
        /// This helper method scans forward to find the next valid jump location.
        /// I look for either an else (same level) or the matching endif.
        /// I also track depth so nested if statements are handled correctly.
        /// </summary>
        private int FindNextJump(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one if block
            int depth = 1;

            for (int i = startIndex; i < commands.Count; i++)
            {
                var cmd = commands[i];
                string typeName = cmd.GetType().Name.ToLower();

                // I identify if, else, and endif commands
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

                    // When depth returns to 0, I have found the matching endif
                    if (depth == 0)
                    {
                        Debug.WriteLine($"    -> EndIf at {i}, jumping to {i + 1}");
                        return i + 1;
                    }
                }
                else if (isElse && depth == 1)
                {
                    // If I find an else at the same level, I jump there instead
                    Debug.WriteLine($"    -> Else at {i}, jumping to {i + 1}");
                    return i + 1;
                }
            }

            // If nothing is found, I return the end of the command list
            return commands.Count;
        }
    }
}