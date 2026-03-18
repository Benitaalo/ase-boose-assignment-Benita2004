using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for control-flow commands.
    /// Builds mini programs by setting our own private fields directly,
    /// then runs them through AppStoredProgram.Run().
    /// </summary>
    [TestClass]
    public class ControlFlowCommandTests
    {
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        private static void SetField(object obj, string fieldName, object value)
        {
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");
            f.SetValue(obj, value);
        }

        // ── WhileUnrestricted ─────────────────────────────────────────────────

        [TestMethod]
        public void While_CountsToFive_VariableEqualsFive()
        {
            var prog = MakeProgram();
            prog.SetVar("count", 0);

            var whileCmd = new WhileUnrestricted();
            SetField(whileCmd, "_conditionText", "count < 5");
            prog.Add(whileCmd);

            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "count");
            SetField(inc, "_valueText", "count + 1");
            prog.Add(inc);

            prog.Add(new EndWhileUnrestricted());

            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("count"));
        }

        [TestMethod]
        public void While_FalseFromStart_BodySkipped()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 10);
            prog.SetVar("result", 0);

            var whileCmd = new WhileUnrestricted();
            SetField(whileCmd, "_conditionText", "x < 5");
            prog.Add(whileCmd);

            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndWhileUnrestricted());

            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("result"));
        }

        // ── ForUnrestricted ───────────────────────────────────────────────────

        [TestMethod]
        public void For_LoopOneToFive_CorrectIterationCount()
        {
            var prog = MakeProgram();
            prog.SetVar("iterations", 0);

            var forCmd = new ForUnrestricted();
            SetField(forCmd, "_varName", "i");
            SetField(forCmd, "_startToken", "1");
            SetField(forCmd, "_endToken", "5");
            SetField(forCmd, "_stepToken", "1");
            prog.Add(forCmd);

            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "iterations");
            SetField(inc, "_valueText", "iterations + 1");
            prog.Add(inc);

            prog.Add(new EndForUnrestricted());

            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("iterations"));
        }

        [TestMethod]
        public void For_StepTwo_CorrectIterationCount()
        {
            var prog = MakeProgram();
            prog.SetVar("iterations", 0);

            var forCmd = new ForUnrestricted();
            SetField(forCmd, "_varName", "i");
            SetField(forCmd, "_startToken", "0");
            SetField(forCmd, "_endToken", "8");
            SetField(forCmd, "_stepToken", "2");
            prog.Add(forCmd);

            var inc = new IntUnrestricted();
            SetField(inc, "_varName", "iterations");
            SetField(inc, "_valueText", "iterations + 1");
            prog.Add(inc);

            prog.Add(new EndForUnrestricted());

            prog.Run();
            Assert.AreEqual("5", prog.GetVarValue("iterations"));
        }

        // ── IfUnrestricted ────────────────────────────────────────────────────

        [TestMethod]
        public void If_ConditionTrue_BodyExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);
            prog.SetVar("result", 0);

            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndIfUnrestricted());

            prog.Run();
            Assert.AreEqual("99", prog.GetVarValue("result"));
        }

        [TestMethod]
        public void If_ConditionFalse_BodySkipped()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 20);
            prog.SetVar("result", 0);

            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            var setResult = new IntUnrestricted();
            SetField(setResult, "_varName", "result");
            SetField(setResult, "_valueText", "99");
            prog.Add(setResult);

            prog.Add(new EndIfUnrestricted());

            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("result"));
        }

        [TestMethod]
        public void IfElse_ConditionFalse_ElseBranchExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 20);
            prog.SetVar("branch", 0);

            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            var setTrue = new IntUnrestricted();
            SetField(setTrue, "_varName", "branch"); SetField(setTrue, "_valueText", "1");
            prog.Add(setTrue);

            prog.Add(new ElseUnrestricted());

            var setFalse = new IntUnrestricted();
            SetField(setFalse, "_varName", "branch"); SetField(setFalse, "_valueText", "2");
            prog.Add(setFalse);

            prog.Add(new EndIfUnrestricted());

            prog.Run();
            Assert.AreEqual("2", prog.GetVarValue("branch"));
        }

        [TestMethod]
        public void IfElse_ConditionTrue_TrueBranchExecutes()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);
            prog.SetVar("branch", 0);

            var ifCmd = new IfUnrestricted();
            SetField(ifCmd, "_conditionText", "x < 10");
            prog.Add(ifCmd);

            var setTrue = new IntUnrestricted();
            SetField(setTrue, "_varName", "branch"); SetField(setTrue, "_valueText", "1");
            prog.Add(setTrue);

            prog.Add(new ElseUnrestricted());

            var setFalse = new IntUnrestricted();
            SetField(setFalse, "_varName", "branch"); SetField(setFalse, "_valueText", "2");
            prog.Add(setFalse);

            prog.Add(new EndIfUnrestricted());

            prog.Run();
            Assert.AreEqual("1", prog.GetVarValue("branch"));
        }
    }
}