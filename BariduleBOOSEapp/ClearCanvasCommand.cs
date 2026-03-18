using System.Drawing;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// A concrete undoable command that clears the drawing canvas.
    /// This is the Command Design Pattern's Concrete Command role.
    ///
    /// Before clearing, it saves a snapshot of the current bitmap so
    /// that Undo() can restore the canvas to exactly what it looked like before.
    /// </summary>
    public class ClearCanvasCommand : IUndoableCommand
    {
        private readonly BenitaAppCanvas _canvas;
        private Bitmap _snapshot;

        public ClearCanvasCommand(BenitaAppCanvas canvas)
        {
            _canvas = canvas;
        }

        /// <summary>Saves a snapshot then clears the canvas to white.</summary>
        public void Execute()
        {
            _snapshot = (Bitmap)((Bitmap)_canvas.getBitmap()).Clone();
            _canvas.ClearCanvas();
        }

        /// <summary>Restores the canvas from the saved snapshot.</summary>
        public void Undo()
        {
            if (_snapshot == null) return;
            using var g = System.Drawing.Graphics.FromImage((Bitmap)_canvas.getBitmap());
            g.DrawImage(_snapshot, 0, 0);
        }

        /// <inheritdoc/>
        public bool CanUndo => _snapshot != null;

        // ── Required by BOOSE ICommand interface ─────────────────────────────
        public BOOSE.StoredProgram Program { get; set; }
        public BOOSE.ICanvas Canvas { get; set; }

        /// <summary>Required by BOOSE ICommand — wires this command to the program.</summary>
        public void Set(BOOSE.StoredProgram program, string parameters)
        {
            Program = program;
        }

        public void Compile() { }
        public void CheckParameters(string[] parameterList) { }
    }
}