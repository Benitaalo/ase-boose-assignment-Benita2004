using BOOSE; 
using System.Diagnostics;
using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace BariduleBOOSEapp 
{
    public class BenitaAppCanvas : ICanvas 
    {
        // bitmap all drawings is done on
        Bitmap CanvasBitmap;

        // graphics object for drawing
        Graphics g;

        // pen position variables
        private int xPos, yPos; 
        Pen pen;

        // This creates a new canvas with given pixel size
        public BenitaAppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize); 
            g = Graphics.FromImage(CanvasBitmap);

            // start position plus default pen settings
            Xpos = 0; 
            Ypos = 0; 
            pen = new Pen(Color.Purple, 2);
            Pen = pen;

            //white background so drawings are visible
            g.Clear(Color.White); 
        }


        // Current pen X and Y position coordinates
        public int Xpos { get => xPos; set => xPos = value; } 
        public int Ypos { get => yPos; set => yPos = value; }

        //expose pen object
        public Pen Pen { get; private set; } 

        public object PenColour 
        { 
            get => pen;
            set
            {
                if (value is int[] rgb && rgb.Length == 3)
                {
                    pen.Color = Color.FromArgb(rgb[0], rgb[1], rgb[2]);
                }
                else
                {
                    throw new ArgumentException("PenColour must be an array of three integers representing RGB values.");
                }
            }

        }

        //This method draws a circle that accepts radius
        public void Circle(int radius, bool filled) 
        {

            Debug.WriteLine($"Circle called - Radius: {radius}, (outline)"); // debug output

            var rect = new Rectangle (Xpos, Ypos, radius *2, radius *2);
            g.DrawEllipse(pen, rect);

        }

        //This method draw a rectangle that accepts width and height
        public void Rect(int width, int height, bool filled)
        {
            Debug.WriteLine($"Rect called - Width: {width}, Height: {height}, Filled: {filled}");

            var rect = new Rectangle(Xpos, Ypos, width, height);


            g.DrawRectangle(pen, rect);
        }

        //This method draws a triangle that accepts width, height
        public void Tri(int width, int height, bool filled)
        {
            Debug.WriteLine($"Tri called - Width: {width}, Height: {height}, (outline)"); // debug output

            Point[] points =
                { new Point(Xpos, Ypos + height), // bottom-left point
                  new Point(Xpos + (width / 2), Ypos),// top point
                  new Point(Xpos + width, Ypos + height)// bottom-right point
                };


            g.DrawPolygon(pen, points);
        }

        public void Clear()
        {
            g.Clear(Color.White); 
        }

        //This draws a line to (x,y) and updates pen position
        public void DrawTo(int x, int y)
        {
            Debug.WriteLine($"DrawTo called - From ({Xpos}, {Ypos}) to ({x}, {y})");

            g.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        // returns the bitmap to be drawn on the form
        public object getBitmap()
        {
            return CanvasBitmap; 
        }

        // move pen to (x,y) without drawing
        public void MoveTo(int x, int y) 

        {
            Debug.WriteLine($"MoveTo called - New position: ({x}, {y})"); 

            Xpos = x;
            Ypos = y;
                      
        }


        // reset pen position
        public void Reset() 
        {
            Xpos = 0;
            Ypos = 0;

        }

        // make a canvas with a new size
        public void Set(int width, int height)
        {
           Debug.WriteLine($"Set called - New size: ({width}, {height})");


            // This recreates the bitmap and clears, resetting pen position
            g.Dispose();
          CanvasBitmap.Dispose();

            
            CanvasBitmap = new Bitmap(width, height); 
            g = Graphics.FromImage(CanvasBitmap); 
            g.Clear(Color.White);

            // reset pen position
            Reset();
        }

        // This sets pen colour method using RGB values
        public void SetColour(int red, int green, int blue)
        {
            Pen.Color = Color.FromArgb(red, green, blue);
        }



        // overloaded triangle method without filled parameter
        public void Tri(int width, int height)
        {
            Tri(width, height, false); 
        }

        // overloaded rectangle method without filled parameter
        public void Rect(int width, int height)
        {
            Rect(width, height, false);
        }

        // overloaded circle method without filled parameter
        public void Circle(int radius)
        {
            Circle(radius, false);
        }

        // write text method in current pen colour at current pen position
        public void WriteText(string text) 
        {
            Debug.WriteLine($"WriteText called - Text: {text}"); 

            using (Font font = new Font("Arial", 12)) 
            {
                using (SolidBrush brush = new SolidBrush(pen.Color)) 
                {
                    g.DrawString(text, font, brush, Xpos, Ypos);
                }
            }
        }

        // This clears canvas to white and resets pen position (0,0)
        public void ClearCanvas()
        {
            Debug.WriteLine("ClearCanvas called"); 

            g.Clear(Color.White); 

            Xpos = 0; 
            Ypos = 0; 
        }
    }
}
 
