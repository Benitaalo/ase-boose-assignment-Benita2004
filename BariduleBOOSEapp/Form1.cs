using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BOOSE; // this gives access to the BOOSE commands and interfaces
using System.Diagnostics;
using System.Linq.Expressions; 

namespace BariduleBOOSEapp // define namespace
{
    public partial class Form1 : Form  // partial class Form1 inherits from Form
    {
        // these objects are needed for BOOSE functionality
        BenitaAppCanvas canvas;
        CommandFactory Factory; 
        StoredProgram Program; 
        IParser Parser; 

        TextBox commandBox;
        Button runButton;
        Button clearButton;
        Button aboutButton;
        TextBox debugBox;

        public Form1()
        {
            InitializeComponent();

            //writes BOOSE about information to debug output window
            Debug.WriteLine(AboutBOOSE.about()); 

            // this creates the custom canvas for drawing
            canvas = new BenitaAppCanvas(800, 450); 

            // Setup BOOSE components
            canvas.Circle(200, false); // draw a big circle on the canvas for reference
            Factory = new BenitaAppCommandFactory(); // create command factory
            Program = new StoredProgram(canvas); // create stored program with the canvas
            Parser = new Parser(Factory, Program); // create parser with factory and program

            // creates textbox which enables me type commands
            commandBox = new TextBox();
            commandBox.Multiline = true;
            commandBox.Size = new Size(250, 250); // set size of textbox
            commandBox.Left = 10; // position textbox on the form
            commandBox.Top = 10; // position textbox on the form
            commandBox.ScrollBars = ScrollBars.Vertical; // enable vertical scrollbar
            commandBox.Font = new Font("Consolas", 10); // set font to Consolas for better readability
                                                        // commandBox.Text = "moveto 100,100\ncircle 100\nmoveto 130,70\ncircle 50"; // default commands

            // this ensures there is no default commands so the form starts blank
            commandBox.Text = "";
            this.Controls.Add(commandBox); // add textbox to the form

            // this button allows me to run commands from the textbox
            runButton = new Button();
            runButton.Text = "Run";
            runButton.Size = new Size(80, 30); // set size of button
            runButton.Left = 10; // position button on the form
            runButton.Top = commandBox.Bottom + 10; // position button below the textbox
            runButton.Click += RunButton_Click; // add click event handler
            this.Controls.Add(runButton); // add button to the form

            // this button allows me to clear the canvas and textbox
            clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Size = new Size(80, 30); // set size of button
            clearButton.Left = runButton.Right + 10; // position button next to run button
            clearButton.Top = commandBox.Bottom + 10; // position button below the textbox
            clearButton.Click += ClearButton_Click; // add click event handler
            this.Controls.Add(clearButton); // add button to the form

            // this button shows about information
            aboutButton = new Button();
            aboutButton.Text = "About";
            aboutButton.Size = new Size(80, 30); // set size of button
            aboutButton.Left = clearButton.Right + 10; // position button next to clear button
            aboutButton.Top = commandBox.Bottom + 10; // position button below the textbox
            aboutButton.Click += AboutButton_Click; // add click event handler
            this.Controls.Add(aboutButton); // add button to the form

            //a textbox to show debug messages inside the program
            debugBox = new TextBox();
            debugBox.Multiline = true;
            debugBox.Size = new Size(250, 200); // set size of textbox
            debugBox.Left = 10; // position textbox on the form
            debugBox.Top = aboutButton.Bottom + 10; // position textbox below the buttons
            debugBox.ScrollBars = ScrollBars.Vertical; // enable vertical scrollbar
            debugBox.Font = new Font("Consolas", 9); // set font to Consolas for better readability
            debugBox.ReadOnly = true; // make textbox read-only

            this.Controls.Add(debugBox); // add textbox to the form



            // this sets up the form properties
            this.Text = "Baridule BOOSE App - Benita's Canvas";
            this.BackColor = Color.LightBlue; // set form background color to light blue
            this.ClientSize = new Size(900, 550); // set form size

            this.Paint += Form1_Paint; // add paint event handler to draw on the form   

        }

        // about button (shows about information)
        private void AboutButton_Click(object? sender, EventArgs e)
        {
            string info = AboutBOOSE.about();
            DebugLog("About information displayed.");
            MessageBox.Show(AboutBOOSE.about(), "About Baridule BOOSE");
        }

        // clear button (clears canvas and textbox)
        private void ClearButton_Click(object? sender, EventArgs e)
        {
            canvas.ClearCanvas();          
            commandBox.Text = "";

            Program = new StoredProgram(canvas); // reset stored program with the canvas
            Parser = new Parser(Factory, Program); // reset parser with factory and program

            DebugLog("Canvas and command box cleared.");
            this.Invalidate(); // refresh the form to show cleared canvas

        }

        
        private void RunButton_Click(object? sender, EventArgs e) // this is the event handler for button click
        {
            try
            {
                DebugLog("Running commands...");

                Program.Clear(); // clear previous program
                DebugLog("Previous program cleared.");

                DebugLog("Parsing commands...");
                Parser.ParseProgram(commandBox.Text); // parse commands from textbox

                DebugLog("Running program");
                Program.Run(); // run the parsed program


                DebugLog("Program executed successfully.");

                this.Invalidate(); // refresh the form to show new drawings
            }

            catch (Exception ex)
            { 

                MessageBox.Show("Error: " + ex.Message, "Command Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
            
        public void DebugMessage(string message)
        {
            debugBox.AppendText(message + Environment.NewLine);
        }

        private void DebugLogToBox(string message)
        {
            debugBox.AppendText(message + Environment.NewLine);
        }

        private void DebugLog(string message)
            {
            Debug.WriteLine(message); // log to debug output window
            DebugLogToBox(message); // log to debug textbox in the form
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; // gets graphics object to draw on the form
            Bitmap bitmap = (Bitmap)canvas.getBitmap(); // get the bitmap from the canvas

            g.DrawImage(bitmap, 280, 10); // draw the bitmap on the form


        }
    }
}

