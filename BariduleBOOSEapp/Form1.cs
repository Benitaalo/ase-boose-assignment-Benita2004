using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BOOSE; 
using System.Diagnostics;
using System.Linq.Expressions; 

namespace BariduleBOOSEapp 
{
    public partial class Form1 : Form  // partial class Form1 inherits from Form
    {
        // these objects are needed for BOOSE functionality
        BenitaAppCanvas canvas;
        CommandFactory Factory; 
        StoredProgram Program; 
        IParser Parser;

        // UI components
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

            //canvas and BOOSE setup
            canvas = new BenitaAppCanvas(800, 450);         
            Factory = new BenitaAppCommandFactory(); 
            Program = new StoredProgram(canvas); 
            Parser = new Parser(Factory, Program); 


            // a visible marker so we know its drawing
            canvas.Circle(200, false); 

            // creates textbox which enables me type commands
            commandBox = new TextBox();
            commandBox.Multiline = true;
            commandBox.Size = new Size(250, 250); 
            commandBox.Left = 10; 
            commandBox.Top = 10; 
            commandBox.ScrollBars = ScrollBars.Vertical; 
            commandBox.Font = new Font("Consolas", 10); 
                                                       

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
            debugBox.Font = new Font("Consolas", 9); 
            debugBox.ReadOnly = true; 

            this.Controls.Add(debugBox); 



            // form properties
            this.Text = "Baridule BOOSE App - Benita's Canvas";
            this.BackColor = Color.LightBlue; 
            this.ClientSize = new Size(900, 550); 

            this.Paint += Form1_Paint;   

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

            Program = new StoredProgram(canvas); 
            Parser = new Parser(Factory, Program); 

            DebugLog("Canvas and command box cleared.");
            this.Invalidate(); 

        }

        // run button (parses and runs commands)
        private void RunButton_Click(object? sender, EventArgs e) // this is the event handler for button click
        {
            try
            {
                DebugLog("Running commands...");

                Program.Clear(); 
                DebugLog("Previous program cleared.");

                DebugLog("Parsing commands...");
                Parser.ParseProgram(commandBox.Text); 

                DebugLog("Running program");
                Program.Run(); 


                DebugLog("Program executed successfully.");

                this.Invalidate(); 
            }

            catch (Exception ex)
            { 

                MessageBox.Show("Error: " + ex.Message, "Command Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // method to append debug messages to the debug textbox
        public void DebugMessage(string message)
        {
            debugBox.AppendText(message + Environment.NewLine);
        }

        private void DebugLogToBox(string message)
        {
            debugBox.AppendText(message + Environment.NewLine);
        }


        // logs debug messages to both output window and debug textbox
        private void DebugLog(string message)
            {
            Debug.WriteLine(message); 
            DebugLogToBox(message); 
        }

       

        // paint event handler to draw the canvas bitmap on the form
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; 
            Bitmap bitmap = (Bitmap)canvas.getBitmap(); 

            g.DrawImage(bitmap, 280, 10); 


        }
    }
}

