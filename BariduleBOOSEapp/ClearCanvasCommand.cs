using System.Drawing;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command clears the canvas.
    /// Before clearing, I save a snapshot of the current drawing so that it can be restored later using Undo().
    /// This follows the Command Design Pattern where I support both Execute and Undo behaviour.
    /// </summary>
    public class ClearCanvasCommand : IUndoableCommand
    {
        /// <summary>
        /// Stores the canvas instance that this command will operate on.
        /// </summary>
        private readonly BenitaAppCanvas _canvas;

        /// <summary>
        /// Stores a snapshot of the canvas before it is cleared so I can restore it during Undo().
        /// </summary>
        private Bitmap _snapshot;

        /// <summary>
        /// This constructor takes in the canvas that will be cleared.
        /// </summary>
        /// <param name="canvas">The canvas to operate on.</param>
        public ClearCanvasCommand(BenitaAppCanvas canvas)
        {
            _canvas = canvas;
        }

        /// <summary>
        /// This method executes the clear command.
        /// I first take a snapshot of the current canvas, then clear it.
        /// </summary>
        public void Execute()
        {
            // I clone the current bitmap so I can restore it later if Undo is called
            _snapshot = (Bitmap)((Bitmap)_canvas.getBitmap()).Clone();

            // Then I clear the canvas
            _canvas.ClearCanvas();
        }

        /// <summary>
        /// This method restores the canvas back to its previous state using the saved snapshot.
        /// </summary>
        public void Undo()
        {
            // If no snapshot exists, there is nothing to restore
            if (_snapshot == null) return;

            // I draw the saved snapshot back onto the canvas
            using var g = System.Drawing.Graphics.FromImage((Bitmap)_canvas.getBitmap());
            g.DrawImage(_snapshot, 0, 0);
        }

        /// <summary>
        /// This property tells whether undo is possible.
        /// </summary>
        public bool CanUndo => _snapshot != null;

        // Required by BOOSE ICommand interface

        /// <summary>
        /// Stores the program reference when this command is linked to the program.
        /// </summary>
        public BOOSE.StoredProgram Program { get; set; }

        /// <summary>
        /// Stores the canvas reference from the BOOSE interface.
        /// </summary>
        public BOOSE.ICanvas Canvas { get; set; }

        /// <summary>
        /// This method links the command to the program.
        /// I store the reference here but do not use parameters for this command.
        /// </summary>
        public void Set(BOOSE.StoredProgram program, string parameters)
        {
            Program = program;
        }

        /// <summary>
        /// No compilation logic is needed for this command.
        /// </summary>
        public void Compile() { }

        /// <summary>
        /// No parameter checking is needed because this command does not take parameters.
        /// </summary>
        public void CheckParameters(string[] parameterList) { }
    }
}