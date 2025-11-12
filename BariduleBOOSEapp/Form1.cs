using BOOSE;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    public partial class Form1 : Form
    {
        BenitaAppCanvas canvas;
        CommandFactory Factory;
        StoredProgram Program;
        IParser Parser;

        public Form1()
        {
            InitializeComponent();
            Debug.WriteLine(AboutBOOSE.about());
            canvas = new BenitaAppCanvas(800, 450);

            canvas.Circle(200, false);

            Factory = new CommandFactory();
            Program = new StoredProgram(canvas);
            Parser = new Parser(Factory, Program);
            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Bitmap bitmap = (Bitmap)canvas.getBitmap();

            Parser.ParseProgram("moveto 100,100\ncircle 100\nmoveto 130,70\ncircle 50");
            Program.Run();

            canvas.MoveTo(300, 120);
            canvas.Rect(120, 80, false);  // Rectangle outline

            canvas.MoveTo(500, 150);
            canvas.Tri(100, 80, false);   // Triangle outline

            
            canvas.MoveTo(200, 350);
            canvas.WriteText("Benita is an aspiring software developer");

           
            
            g.DrawImage(bitmap, 0, 0);
        }
    }
}
