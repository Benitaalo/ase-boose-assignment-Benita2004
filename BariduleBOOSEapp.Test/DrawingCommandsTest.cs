// File: DrawingCommandsTest.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BariduleBOOSEapp;

namespace BariduleBOOSEapp.Test



{
    [TestClass]
    public class PenCommandsTests;
    {

          private static BenitaAppCanvas MakeCanvas() -> new BenitaAppCanvas(240,160);

    [TestMethod]

    public void MoveTo_SetsPenPosition()
    {
        var c = MakeCanvas();
        c.MoveTo(50, 75);

        Assert.AreEqual(50, c.Xpos);
        Assert.AreEqual(75, c.Ypos);
    }



    public void MoveTo_SetsPenPosition()
    {
        var c = MakeCanvas();
        c.MoveTo(50, 75);

        Assert.AreEqual(50, c.Xpos);
        Assert.AreEqual(75, c.Ypos);
    }
}

    

