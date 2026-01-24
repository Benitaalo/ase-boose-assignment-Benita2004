using System;
using System.Drawing;
using System.Windows.Forms;
using BOOSE; 
using System.Diagnostics;


namespace BariduleBOOSEapp 
{
    /// <summary>
    /// Main WinForms window for the app
    /// Hosts the command textbox, buttons, and debug output and  displays the drawing bitmap produced by <see cref="BenitaAppCanvas"/>
    /// </summary>
    public partial class Form1 : Form  
    {
        /// <summary>The drawing surface the program renders onto</summary>             
        BenitaAppCanvas canvas;
        /// <summary>Resolves text keywords to command objects.</summary>
        CommandFactory Factory;
        /// <summary>Holds parsed commands ready to run</summary>
        StoredProgram Program; 
        /// <summary>Parses the user's text into commands.</summary>
        IParser BaseParser;
        AppParser Parser;

        // UI components
        TextBox commandBox;
        Button runButton;
        Button clearButton;
        Button aboutButton;
        TextBox debugBox;

        /// <summary>
        /// The Form1 constructor sets up the form, BOOSE components, and UI elements
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            //writes BOOSE about information to debug output window
            Debug.WriteLine(AboutBOOSE.about());

            //canvas and BOOSE setup
            canvas = new BenitaAppCanvas(1100, 750);         
            Factory = new BenitaAppCommandFactory(); 
            Program = new AppStoredProgram(canvas); 
            BaseParser = new Parser(Factory, Program); 
            Parser = new AppParser(BaseParser);


            // creates textbox which enables me type commands
            commandBox = new TextBox();
            commandBox.Multiline = true;
            commandBox.Size = new Size(250, 250); 
            commandBox.Left = 10; 
            commandBox.Top = 10; 
            commandBox.ScrollBars = ScrollBars.Vertical; 
            commandBox.Font = new Font("Arial", 10); 
                                                       

            // this ensures there is no default commands so the form starts blank
            commandBox.Text = "";
            this.Controls.Add(commandBox);

            // run button to execute commands
            runButton = new Button();
            runButton.Text = "Run";
            runButton.Size = new Size(80, 30); 
            runButton.Left = 10; 
            runButton.Top = commandBox.Bottom + 10; 
            runButton.Click += RunButton_Click; 
            this.Controls.Add(runButton);

            // clear button to clear canvas and textbox
            clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Size = new Size(80, 30); 
            clearButton.Left = runButton.Right + 10; 
            clearButton.Top = commandBox.Bottom + 10; 
            clearButton.Click += ClearButton_Click; 
            this.Controls.Add(clearButton);

            //about button to show about information
            aboutButton = new Button();
            aboutButton.Text = "About";
            aboutButton.Size = new Size(80, 30); 
            aboutButton.Left = clearButton.Right + 10; 
            aboutButton.Top = commandBox.Bottom + 10; 
            aboutButton.Click += AboutButton_Click; 
            this.Controls.Add(aboutButton);

            //debug textbox to show debug messages
            debugBox = new TextBox();
            debugBox.Multiline = true;
            debugBox.Size = new Size(250, 200); 
            debugBox.Left = 10; 
            debugBox.Top = aboutButton.Bottom + 10; 
            debugBox.ScrollBars = ScrollBars.Vertical; 
            debugBox.Font = new Font("Arial", 9); 
            debugBox.ReadOnly = true; 
            this.Controls.Add(debugBox); 


            // form properties
            this.Text = "Baridule BOOSE App - Benita's Canvas";
            this.BackColor = Color.LightBlue; 
            this.ClientSize = new Size(900, 550); 

            this.Paint += Form1_Paint;   

        }

        /// <summary>
        /// about button (shows about information)
        /// </summary>
        /// <param name="sender">The about button that raised the event </param>
        /// <param name="e">Standard click event data </param>
        private void AboutButton_Click(object? sender, EventArgs e)
        {
            string info = AboutBOOSE.about();
            DebugLog("About information displayed.");
            MessageBox.Show(AboutBOOSE.about(), "About Baridule BOOSE");
        }

        /// <summary>
        ///  clear button (clears canvas and textbox)
        /// </summary>
        /// <param name="sender">The clear button that raised the event </param>
        /// <param name="e">Standard click event data </param>
        private void ClearButton_Click(object? sender, EventArgs e)
        {
            canvas.ClearCanvas();          
            commandBox.Text = "";

            Program = new AppStoredProgram(canvas); 
            BaseParser = new Parser(Factory, Program); 
            Parser = new AppParser(BaseParser);

            DebugLog("Canvas and command box cleared.");
            this.Invalidate(); 

        }


        /// <summary>
        ///  run button (parses and runs commands)
        /// </summary>
        /// <param name="sender">The run button that raised the event </param>
        /// <param name="e">Standard click event data </param>
       private void RunButton_Click(object? sender, EventArgs e) // this is the event handler for button click
        {
            try
            {
                DebugLog("Running commands...");

                DebugLog("Parsing commands...");
                Parser.ParseProgram(commandBox.Text); 

                DebugLog("Running program");
                Program.Run(); 


                DebugLog("Program has executed successfully.");

                this.Invalidate(); 
            }

            catch (Exception ex)
            { 

                MessageBox.Show("Error: " + ex.Message, "Command Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        /// <summary>
        /// method to log debug messages to the debug textbox
        /// </summary>
        /// <param name="message">Status note to show user </param>
        private void DebugLogToBox(string message)
        {
            debugBox.AppendText(message + Environment.NewLine);
        }

        /// <summary>
        /// logs debug messages to both output window and debug textbox
        /// </summary>
        /// <param name="message">Status note to show user </param>
        private void DebugLog(string message)
            {
            Debug.WriteLine(message); 
            DebugLogToBox(message); 
        }

        /// <summary>
        /// paint event handler to draw the canvas bitmap on the form
        /// </summary>
        /// <param name="sender">The form receiving the paint event </param>
        /// <param name="e">Paint event data </param>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; 
            Bitmap bitmap = (Bitmap)canvas.getBitmap(); 

            g.DrawImage(bitmap, 280, 10); 


        }
    }
}

