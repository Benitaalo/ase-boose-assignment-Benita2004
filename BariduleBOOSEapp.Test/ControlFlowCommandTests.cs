using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// This test class checks the control-flow commands in my application.
    /// I build small test programs by setting private fields directly,
    /// then run them through AppStoredProgram.Run() to confirm the logic works correctly.
    /// </summary>
    [TestClass]
    public class ControlFlowCommandTests
    {
        /// <summary>
        /// This helper method creates a fresh AppStoredProgram with a test canvas.
        /// I use it so each test starts with a clean program.
        /// </summary>
        /// <returns>A new AppStoredProgram instance for testing.</returns>
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        /// <summary>
        /// This helper method sets a private field on an object using reflection.
        /// I use it in my tests so I can inject values directly into command objects.
        /// </summary>
        /// <param name="obj">The object whose field I want to set.</param>
        /// <param name="fieldName">The name of the private field.</param>
        /// <param name="value">The value to assign to the field.</param>
        private static void SetField(object obj, string fieldName, object value)
        {
            // I use reflection here to access the private field
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);

            // I make sure the field actually exists before trying to set it
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");

            // Then I assign the test value to the field
            f.SetValue(obj, value);
        }

        /// <summary>
        /// This test checks that a while loop runs until count reaches 5.
        /// </summary>
        [TestMethod]
        public void While_CountsToFive_VariableEqualsFive()
        {
            var prog = MakeProgram();
            prog.SetVar("count", 0);

            // I create a while command with the condition count < 5
            var whileCmd = new WhileUnrestricted();
            SetField(whileCmd, "_conditionText", "count < 5");
            prog.Add(whileCmd);

            // Inside the loop I increment count by 1
            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "count");
            SetField(inc, "_valueText", "count + 1");
            prog.Add(inc);

            prog.Add(new EndWhileUnrestricted());

            // After running, count should be 5
            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("count"));
        }

        /// <summary>
        /// This test checks that if the while condition is false from the start,
        /// the loop body is skipped completely.
        /// </summary>
        [TestMethod]
        public void While_FalseFromStart_BodySkipped()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 10);
            prog.SetVar("result", 0);

            // The condition is false immediately because x is already 10
            var whileCmd = new WhileUnrestricted();
            SetField(whileCmd, "_conditionText", "x < 5");
            prog.Add(whileCmd);

            // This assignment should never execute
            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndWhileUnrestricted());

            // Result should stay at 0 because the loop body is skipped
            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("result"));
        }

        /// <summary>
        /// This test checks that a for loop from 1 to 5 runs the correct number of times.
        /// </summary>
        [TestMethod]
        public void For_LoopOneToFive_CorrectIterationCount()
        {
            var prog = MakeProgram();
            prog.SetVar("iterations", 0);

            // I set up a for loop from 1 to 5 with a step of 1
            var forCmd = new ForUnrestricted();
            SetField(forCmd, "_varName", "i");
            SetField(forCmd, "_startToken", "1");
            SetField(forCmd, "_endToken", "5");
            SetField(forCmd, "_stepToken", "1");
            prog.Add(forCmd);

            // Each loop iteration increments the iterations counter
            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "iterations");
            SetField(inc, "_valueText", "iterations + 1");
            prog.Add(inc);

            prog.Add(new EndForUnrestricted());

            // The loop should run 5 times
            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("iterations"));
        }

        /// <summary>
        /// This test checks that a for loop with a step of 2 runs the correct number of times.
        /// </summary>
        [TestMethod]
        public void For_StepTwo_CorrectIterationCount()
        {
            var prog = MakeProgram();
            prog.SetVar("iterations", 0);

            // I set up a for loop from 0 to 8 stepping by 2
            var forCmd = new ForUnrestricted();
            SetField(forCmd, "_varName", "i");
            SetField(forCmd, "_startToken", "0");
            SetField(forCmd, "_endToken", "8");
            SetField(forCmd, "_stepToken", "2");
            prog.Add(forCmd);

            // Each iteration increments the counter
            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "iterations");
            SetField(inc, "_valueText", "iterations + 1");
            prog.Add(inc);

            prog.Add(new EndForUnrestricted());

            // The values are 0, 2, 4, 6, 8 so it should run 5 times
            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("iterations"));
        }

        /// <summary>
        /// This test checks that when an if condition is true,
        /// the body of the if statement executes.
        /// </summary>
        [TestMethod]
        public void If_ConditionTrue_BodyExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);
            prog.SetVar("result", 0);

            // The condition is true because x is less than 10
            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            // This assignment should execute
            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndIfUnrestricted());

            // Result should change to 99
            prog.Run();
            Assert.AreEqual("99", prog.GetVarValue("result"));
        }

        /// <summary>
        /// This test checks that when an if condition is false,
        /// the body of the if statement is skipped.
        /// </summary>
        [TestMethod]
        public void If_ConditionFalse_BodySkipped()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 20);
            prog.SetVar("result", 0);

            // The condition is false because x is not less than 10
            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            // This assignment should be skipped
            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndIfUnrestricted());

            // Result should remain unchanged
            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("result"));
        }

        /// <summary>
        /// This test checks that when an if/else condition is false,
        /// the else branch executes.
        /// </summary>
        [TestMethod]
        public void IfElse_ConditionFalse_ElseBranchExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 20);
            prog.SetVar("branch", 0);

            // The if condition is false
            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            // This true branch should be skipped
            var setTrue = new IntUnrestricted();
            SetField(setTrue, "_varName", "branch");
            SetField(setTrue, "_valueText", "1");
            prog.Add(setTrue);

            prog.Add(new ElseUnrestricted());

            // This else branch should execute instead
            var setFalse = new IntUnrestricted();
            SetField(setFalse, "_varName", "branch");
            SetField(setFalse, "_valueText", "2");
            prog.Add(setFalse);

            prog.Add(new EndIfUnrestricted());

            // Branch should end up as 2
            prog.Run();
            Assert.AreEqual("2", prog.GetVarValue("branch"));
        }

        /// <summary>
        /// This test checks that when an if/else condition is true,
        /// the true branch executes and the else branch is skipped.
        /// </summary>
        [TestMethod]
        public void IfElse_ConditionTrue_TrueBranchExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);
            prog.SetVar("branch", 0);

            // The if condition is true
            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            // This true branch should execute
            var setTrue = new IntUnrestricted();
            SetField(setTrue, "_varName", "branch");
            SetField(setTrue, "_valueText", "1");
            prog.Add(setTrue);

            prog.Add(new ElseUnrestricted());

            // This else branch should be skipped
            var setFalse = new IntUnrestricted();
            SetField(setFalse, "_varName", "branch");
            SetField(setFalse, "_valueText", "2");
            prog.Add(setFalse);

            prog.Add(new EndIfUnrestricted());

            // Branch should end up as 1
            prog.Run();
            Assert.AreEqual("1", prog.GetVarValue("branch"));
        }
    }
}