using System;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Main WinForms window for the Baridule BOOSE Application.
    ///
    /// Layout:
    ///   Left panel  — command text box, Run / Clear / About / Undo / Redo buttons, debug output box.
    ///   Right panel — the BenitaAppCanvas drawing area.
    ///
    /// Component 2 additions:
    ///   - Undo and Redo buttons wired to CommandHistory (Command Design Pattern).
    ///   - Clear button now executes a ClearCanvasCommand through CommandHistory
    ///     so the clear can be undone.
    /// </summary>
    public partial class Form1 : Form
    {
        // ── BOOSE components ──────────────────────────────────────────────────
        /// <summary>The drawing surface all BOOSE commands render onto.</summary>
        private BenitaAppCanvas _canvas;

        /// <summary>Factory that maps keywords to command objects (Factory Pattern).</summary>
        private CommandFactory _factory;

        /// <summary>Holds parsed commands and runs them.</summary>
        private AppStoredProgram _program;

        /// <summary>Inner BOOSE parser instance.</summary>
        private IParser _baseParser;

        /// <summary>Wrapper that cleans script text before passing to BOOSE parser.</summary>
        private AppParser _parser;

        // ── UI controls ───────────────────────────────────────────────────────
        private TextBox _commandBox;
        private Button _runButton;
        private Button _clearButton;
        private Button _aboutButton;
        private Button _undoButton;
        private Button _redoButton;
        private TextBox _debugBox;

        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Initialises the form, the BOOSE components, and all UI controls.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Write BOOSE about info to the debug output window on startup
            Debug.WriteLine(AboutBOOSE.about());

            // ── Initialise BOOSE stack ────────────────────────────────────────
            _canvas = new BenitaAppCanvas(1100, 750);
            _factory = new BenitaAppCommandFactory();
            _program = new AppStoredProgram(_canvas);
            _baseParser = new Parser(_factory, _program);
            _parser = new AppParser(_baseParser);

            // ── Command box ───────────────────────────────────────────────────
            _commandBox = new TextBox();
            _commandBox.Multiline = true;
            _commandBox.Size = new Size(255, 260);
            _commandBox.Location = new Point(10, 10);
            _commandBox.ScrollBars = ScrollBars.Vertical;
            _commandBox.Font = new Font("Courier New", 9);
            _commandBox.Text = "";
            this.Controls.Add(_commandBox);

            // ── Row 1 buttons: Run | Clear | About ────────────────────────────
            int btnTop = _commandBox.Bottom + 8;

            _runButton = new Button();
            _runButton.Text = "Run";
            _runButton.Size = new Size(75, 28);
            _runButton.Location = new Point(10, btnTop);
            _runButton.Click += RunButton_Click;
            this.Controls.Add(_runButton);

            _clearButton = new Button();
            _clearButton.Text = "Clear";
            _clearButton.Size = new Size(75, 28);
            _clearButton.Location = new Point(_runButton.Right + 6, btnTop);
            _clearButton.Click += ClearButton_Click;
            this.Controls.Add(_clearButton);

            _aboutButton = new Button();
            _aboutButton.Text = "About";
            _aboutButton.Size = new Size(75, 28);
            _aboutButton.Location = new Point(_clearButton.Right + 6, btnTop);
            _aboutButton.Click += AboutButton_Click;
            this.Controls.Add(_aboutButton);

            // ── Row 2 buttons: Undo | Redo ────────────────────────────────────
            int row2Top = _runButton.Bottom + 6;

            _undoButton = new Button();
            _undoButton.Text = "Undo";
            _undoButton.Size = new Size(75, 28);
            _undoButton.Location = new Point(10, row2Top);
            _undoButton.Click += UndoButton_Click;
            this.Controls.Add(_undoButton);

            _redoButton = new Button();
            _redoButton.Text = "Redo";
            _redoButton.Size = new Size(75, 28);
            _redoButton.Location = new Point(_undoButton.Right + 6, row2Top);
            _redoButton.Click += RedoButton_Click;
            this.Controls.Add(_redoButton);

            // ── Debug output box ──────────────────────────────────────────────
            _debugBox = new TextBox();
            _debugBox.Multiline = true;
            _debugBox.Size = new Size(255, 160);
            _debugBox.Location = new Point(10, _undoButton.Bottom + 8);
            _debugBox.ScrollBars = ScrollBars.Vertical;
            _debugBox.Font = new Font("Arial", 9);
            _debugBox.ReadOnly = true;
            this.Controls.Add(_debugBox);

            // ── Form properties ───────────────────────────────────────────────
            this.Text = "Baridule BOOSE App — Benita's Canvas";
            this.BackColor = Color.LightBlue;
            this.ClientSize = new Size(940, 580);
            this.Paint += Form1_Paint;
        }

        // ── Button handlers ───────────────────────────────────────────────────

        /// <summary>
        /// Parses and runs the BOOSE program typed in the command box.
        /// A fresh AppStoredProgram is created each run so stale state is cleared.
        /// CommandHistory is also cleared before each run.
        /// </summary>
        private void RunButton_Click(object sender, EventArgs e)
        {
            try
            {
                string raw = _commandBox.Text;

                // Strip non-printable ASCII characters that can come from copy-paste
                string clean = System.Text.RegularExpressions.Regex
                    .Replace(raw, @"[^\u0020-\u007E\r\n]", "");

                if (string.IsNullOrWhiteSpace(clean)) return;

                // Fresh BOOSE stack every run to avoid stale state
                _program = new AppStoredProgram(_canvas);
                _baseParser = new Parser(_factory, _program);
                _parser = new AppParser(_baseParser);

                // Clear undo/redo history for the new run
                CommandHistory.Instance.Clear();

                _parser.ParseProgram(clean);
                _program.Run();

                DebugLog("Program ran successfully.");
                this.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "BOOSE Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Clears the canvas and command box.
        /// The canvas clear is routed through CommandHistory so it can be undone.
        /// </summary>
        private void ClearButton_Click(object sender, EventArgs e)
        {
            // Execute the clear through CommandHistory so Undo restores the drawing
            CommandHistory.Instance.Execute(new ClearCanvasCommand(_canvas));

            _commandBox.Text = "";

            // Reset the BOOSE stack
            _program = new AppStoredProgram(_canvas);
            _baseParser = new Parser(_factory, _program);
            _parser = new AppParser(_baseParser);

            DebugLog("Canvas cleared. (Undo to restore)");
            this.Invalidate();
        }

        /// <summary>
        /// Undoes the most recent undoable action (e.g. a canvas clear).
        /// </summary>
        private void UndoButton_Click(object sender, EventArgs e)
        {
            if (CommandHistory.Instance.CanUndo)
            {
                CommandHistory.Instance.Undo();
                DebugLog("Undo performed.");
                this.Invalidate();
            }
            else
            {
                DebugLog("Nothing to undo.");
            }
        }

        /// <summary>
        /// Re-executes the most recently undone action.
        /// </summary>
        private void RedoButton_Click(object sender, EventArgs e)
        {
            if (CommandHistory.Instance.CanRedo)
            {
                CommandHistory.Instance.Redo();
                DebugLog("Redo performed.");
                this.Invalidate();
            }
            else
            {
                DebugLog("Nothing to redo.");
            }
        }

        /// <summary>
        /// Displays the BOOSE about information in a message box.
        /// </summary>
        private void AboutButton_Click(object sender, EventArgs e)
        {
            DebugLog("About displayed.");
            MessageBox.Show(AboutBOOSE.about(), "About Baridule BOOSE",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Paint and helpers ─────────────────────────────────────────────────

        /// <summary>
        /// Draws the canvas bitmap onto the right side of the form.
        /// </summary>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Bitmap bitmap = (Bitmap)_canvas.getBitmap();
            e.Graphics.DrawImage(bitmap, 280, 10);
        }

        /// <summary>Writes a message to both the debug output window and the debug text box.</summary>
        private void DebugLog(string message)
        {
            Debug.WriteLine(message);
            _debugBox.AppendText(message + Environment.NewLine);
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}