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
        Bitmap CanvasBitmap; 
        Graphics g;

        // pen position variables
        private int xPos, yPos; 
        Pen pen;


        public BenitaAppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize); 
            g = Graphics.FromImage(CanvasBitmap);

            // starts position plus default pen settings
            Xpos = 0; 
            Ypos = 0; 
            pen = new Pen(Color.Purple, 2);
            Pen = pen;

            //white background so drawings are visible
            g.Clear(Color.White); 
        }


        // pen position properties
        public int Xpos { get => xPos; set => xPos = value; } 
        public int Ypos { get => yPos; set => yPos = value; }

        //expose pen object
        public Pen Pen { get; private set; } 

        public object PenColour { get => throw new NotImplementedException(); set => throw new NotImplementedException(); } 

        public void Circle(int radius, bool filled) 
        {

            Debug.WriteLine($"Circle called - Radius: {radius}, Filled: {filled}"); // debug output

            var rect = new Rectangle(Xpos, Ypos, radius *2, radius *2); 

            if (filled)
            {
                using (var brush = new SolidBrush(pen.Color)) 
                {
                    g.FillEllipse(brush, rect); 
                }
            }
            else
            {
                g.DrawEllipse(pen, rect); 
            }
        }

        public void Clear()
        {
            g.Clear(Color.White); 
        }

        //draw a line from current pen position to (x,y)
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


        // draw rectangle method
        public void Rect(int width, int height, bool filled) 
        {
            Debug.WriteLine($"Rect called - Width: {width}, Height: {height}, Filled: {filled}"); 

            var rect = new Rectangle(Xpos, Ypos, width, height);

            if (filled)
            {
                using (var brush = new SolidBrush(pen.Color)) 
                {
                    g.FillRectangle(brush, rect); 
                }
            }
            else
            {
                g.DrawRectangle(pen, rect);
            }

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


            // get rid of old graphics and bitmap
            g.Dispose();
          CanvasBitmap.Dispose();

            // create new bitmap and graphics
            CanvasBitmap = new Bitmap(width, height); 
            g = Graphics.FromImage(CanvasBitmap); 
            g.Clear(Color.White);

            // reset pen position
            Reset();
        }

        // set pen colour method
        public void SetColour(int red, int green, int blue)
        {
            Pen.Color = Color.FromArgb(red, green, blue);
        }


        // draw triangle method
        public void Tri(int width, int height, bool filled) 
        {
            Debug.WriteLine($"Tri called - Width: {width}, Height: {height}, Filled: {filled}"); // debug output

            Point[] points =
                { new Point(Xpos, Ypos + height), // bottom-left point
                  new Point(Xpos + (width / 2), Ypos),// top point
                  new Point(Xpos + width, Ypos + height)// bottom-right point
                };

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color)) 
                {
                    g.FillPolygon(brush, points); 

                }

            }
            else
            {
                g.DrawPolygon(pen, points); 
            }
        }

        // overloaded triangle method without filled parameter
        public void Tri(int width, int height)
        {
            Tri(width, height, false); 
        }


        // write text method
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

        // clear canvas method
        public void ClearCanvas()
        {
            Debug.WriteLine("ClearCanvas called"); 

            g.Clear(Color.White); 

            Xpos = 100; 
            Ypos = 100; 
        }
    }
}
 
