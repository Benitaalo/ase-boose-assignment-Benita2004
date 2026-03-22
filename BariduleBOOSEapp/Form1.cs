using System;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This is the main WinForms window for my Baridule BOOSE application.
    /// I use it to bring together the user interface, the canvas, the parser,
    /// and the stored program so the user can type commands and see the output drawn.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// This is the drawing canvas that all BOOSE commands render onto.
        /// </summary>
        private BenitaAppCanvas _canvas;

        /// <summary>
        /// I use this factory to convert command keywords into the correct command objects.
        /// </summary>
        private CommandFactory _factory;

        /// <summary>
        /// This stores the parsed commands and is responsible for running them.
        /// </summary>
        private AppStoredProgram _program;

        /// <summary>
        /// This is my custom parser which reads the script and creates command objects.
        /// </summary>
        private AppParser _parser;

        /// <summary>
        /// Text box where the user types the BOOSE commands.
        /// </summary>
        private TextBox _commandBox;

        /// <summary>
        /// Button used to run the program entered in the command box.
        /// </summary>
        private Button _runButton;

        /// <summary>
        /// Button used to clear the canvas and command box.
        /// </summary>
        private Button _clearButton;

        /// <summary>
        /// Button used to display information about BOOSE.
        /// </summary>
        private Button _aboutButton;

        /// <summary>
        /// Button used to undo the most recent undoable action.
        /// </summary>
        private Button _undoButton;

        /// <summary>
        /// Button used to redo the most recently undone action.
        /// </summary>
        private Button _redoButton;

        /// <summary>
        /// Text box used to show debug and status messages to the user.
        /// </summary>
        private TextBox _debugBox;

        /// <summary>
        /// This constructor sets up the form, initialises the BOOSE objects,
        /// and creates all the user interface controls.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // I write the BOOSE about information to the debug output when the form starts
            Debug.WriteLine(AboutBOOSE.about());

            // Here I initialise the main BOOSE objects my application depends on
            _canvas = new BenitaAppCanvas(1100, 750);
            _factory = new BenitaAppCommandFactory();
            _program = new AppStoredProgram(_canvas);

            // I connect my custom parser to the factory and the stored program
            _parser = new AppParser(_factory, _program);

            // Here I create the main command input text box
            _commandBox = new TextBox();
            _commandBox.Multiline = true;
            _commandBox.Size = new Size(255, 260);
            _commandBox.Location = new Point(10, 10);
            _commandBox.ScrollBars = ScrollBars.Vertical;
            _commandBox.Font = new Font("Courier New", 9);
            _commandBox.Text = "";
            this.Controls.Add(_commandBox);

            // I position the first row of buttons just underneath the command box
            int btnTop = _commandBox.Bottom + 8;

            // This is the Run button
            _runButton = new Button();
            _runButton.Text = "Run";
            _runButton.Size = new Size(75, 28);
            _runButton.Location = new Point(10, btnTop);
            _runButton.Click += RunButton_Click;
            this.Controls.Add(_runButton);

            // This is the Clear button
            _clearButton = new Button();
            _clearButton.Text = "Clear";
            _clearButton.Size = new Size(75, 28);
            _clearButton.Location = new Point(_runButton.Right + 6, btnTop);
            _clearButton.Click += ClearButton_Click;
            this.Controls.Add(_clearButton);

            // This is the About button
            _aboutButton = new Button();
            _aboutButton.Text = "About";
            _aboutButton.Size = new Size(75, 28);
            _aboutButton.Location = new Point(_clearButton.Right + 6, btnTop);
            _aboutButton.Click += AboutButton_Click;
            this.Controls.Add(_aboutButton);

            // I position the second row of buttons underneath the first row
            int row2Top = _runButton.Bottom + 6;

            // This is the Undo button
            _undoButton = new Button();
            _undoButton.Text = "Undo";
            _undoButton.Size = new Size(75, 28);
            _undoButton.Location = new Point(10, row2Top);
            _undoButton.Click += UndoButton_Click;
            this.Controls.Add(_undoButton);

            // This is the Redo button
            _redoButton = new Button();
            _redoButton.Text = "Redo";
            _redoButton.Size = new Size(75, 28);
            _redoButton.Location = new Point(_undoButton.Right + 6, row2Top);
            _redoButton.Click += RedoButton_Click;
            this.Controls.Add(_redoButton);

            // Here I create the debug output box so messages can be shown on the form
            _debugBox = new TextBox();
            _debugBox.Multiline = true;
            _debugBox.Size = new Size(255, 160);
            _debugBox.Location = new Point(10, _undoButton.Bottom + 8);
            _debugBox.ScrollBars = ScrollBars.Vertical;
            _debugBox.Font = new Font("Arial", 9);
            _debugBox.ReadOnly = true;
            this.Controls.Add(_debugBox);

            // Finally I set up the main form appearance and paint event
            this.Text = "Baridule BOOSE App — Benita's Canvas";
            this.BackColor = Color.LightBlue;
            this.ClientSize = new Size(940, 580);
            this.Paint += Form1_Paint;
        }

        /// <summary>
        /// This method runs when the Run button is clicked.
        /// I take the text from the command box, clean it, parse it,
        /// and then execute the BOOSE program.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void RunButton_Click(object sender, EventArgs e)
        {
            try
            {
                string raw = _commandBox.Text;

                // I remove non-printable characters here because they can sometimes appear after copy and paste
                string clean = System.Text.RegularExpressions.Regex
                    .Replace(raw, @"[^\u0020-\u007E\r\n]", "");

                // If the input is empty, there is nothing to run
                if (string.IsNullOrWhiteSpace(clean)) return;

                // I create a fresh stored program each time so old program state does not carry over
                _program = new AppStoredProgram(_canvas);

                // I reconnect the parser to the new program instance
                _parser = new AppParser(_factory, _program);

                // I also clear the undo and redo history for the new run
                CommandHistory.Instance.Clear();

                // Here I parse and run the cleaned script
                _parser.ParseProgram(clean);
                _program.Run();

                DebugLog("Program ran successfully.");
                this.Invalidate();
            }
            catch (Exception ex)
            {
                // If something goes wrong, I show the error in a message box
                MessageBox.Show("Error: " + ex.Message, "BOOSE Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// This method runs when the Clear button is clicked.
        /// I clear the canvas through CommandHistory so the action can be undone,
        /// and then I reset the command box and BOOSE program state.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void ClearButton_Click(object sender, EventArgs e)
        {
            // I execute the clear action through CommandHistory so Undo can restore the canvas
            CommandHistory.Instance.Execute(new ClearCanvasCommand(_canvas));

            // I also clear the text in the command input box
            _commandBox.Text = "";

            // Then I reset the BOOSE program and parser
            _program = new AppStoredProgram(_canvas);
            _parser = new AppParser(_factory, _program);

            DebugLog("Canvas cleared. (Undo to restore)");
            this.Invalidate();
        }

        /// <summary>
        /// This method runs when the Undo button is clicked.
        /// I undo the most recent undoable action if one exists.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void UndoButton_Click(object sender, EventArgs e)
        {
            // I first check whether there is anything available to undo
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
        /// This method runs when the Redo button is clicked.
        /// I re-execute the most recently undone action if possible.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void RedoButton_Click(object sender, EventArgs e)
        {
            // I first check whether there is anything available to redo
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
        /// This method runs when the About button is clicked.
        /// I display the BOOSE about information in a message box.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void AboutButton_Click(object sender, EventArgs e)
        {
            DebugLog("About displayed.");
            MessageBox.Show(AboutBOOSE.about(), "About Baridule BOOSE",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// This paint method draws the current canvas bitmap onto the form.
        /// </summary>
        /// <param name="sender">The object that triggered the paint event.</param>
        /// <param name="e">Provides data for the paint event.</param>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // I get the latest bitmap from the canvas and draw it on the right side of the form
            Bitmap bitmap = (Bitmap)_canvas.getBitmap();
            e.Graphics.DrawImage(bitmap, 280, 10);
        }

        /// <summary>
        /// This helper method writes a message to both the debug output
        /// and the debug text box on the form.
        /// </summary>
        /// <param name="message">The message to write.</param>
        private void DebugLog(string message)
        {
            // I write to the Visual Studio debug output
            Debug.WriteLine(message);

            // I also append the same message to the on-screen debug box
            _debugBox.AppendText(message + Environment.NewLine);
        }

        /// <summary>
        /// This load event is currently unused.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the load event.</param>
        private void Form1_Load(object sender, EventArgs e) { }

        /// <summary>
        /// This second load event is also currently unused.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the load event.</param>
        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}