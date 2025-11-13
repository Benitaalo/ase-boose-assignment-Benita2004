using BOOSE; // import BOOSE namespace
using System.Diagnostics;// import System.Diagnostics namespace
using System; // import System namespace
using System.Collections.Generic;//import System.Collections.Generic namespace
using System.Linq;//import System.Linq namespace
using System.Text;//import System.Text namespace
using System.Threading.Tasks;//import System.Threading.Tasks namespace
using System.Drawing;// import System.Drawing namespace

namespace BariduleBOOSEapp // define namespace
{
    public class BenitaAppCanvas : ICanvas // implement ICanvas interface
    {
        Bitmap CanvasBitmap; // bitmap to draw on 
        Graphics g; // graphics object to draw on the bitmap
        private int xPos, yPos; // this shows pen position when drawing
        Pen pen;


        public BenitaAppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(800, 600); // create bitmap of form size
            g = Graphics.FromImage(CanvasBitmap); // create graphics object from bitmap
            Xpos = 100; // initial pen position
            Ypos = 100; // initial pen position
            pen = new Pen(Color.Purple, 2); // pen with purple color and 2 pixel width
            Pen = pen;
            g.Clear(Color.White); // filled background with white so it's visible
        }
        public int Xpos { get => xPos; set => xPos = value; } // pen X position
        public int Ypos { get => yPos; set => yPos = value; } // pen Y position
        public Pen Pen { get; private set; } // pen object
        public object PenColour { get => throw new NotImplementedException(); set => throw new NotImplementedException(); } // pen color

        public void Circle(int radius, bool filled) // draw circle method
        {

            Debug.WriteLine($"Circle called - Radius: {radius}, Filled: {filled}"); // debug output

            if (filled)
            {
                SolidBrush brush = new SolidBrush(Color.Purple); // brush with purple color
                g.FillEllipse(brush, Xpos, Ypos, radius * 2, radius * 2); // filled circle
                brush.Dispose();// dispose brush
            }
            else
            {
                g.DrawEllipse(pen, Xpos, Ypos, radius * 2, radius * 2);// circle outline
            }
        }

        public void Clear()
        {
            g.Clear(Color.White); // filled background with white so it's visible
        }

        public void DrawTo(int x, int y)
        {
            Debug.WriteLine($"DrawTo called - From ({Xpos}, {Ypos}) to ({x
                }, {y})"); // debug output
            g.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        public object getBitmap()
        {
            return CanvasBitmap; // returns the bitmap to be drawn on the form
        }

        public void MoveTo(int x, int y) // move pen to position
        {
            Debug.WriteLine($"MoveTo called - New position: ({x}, {y})"); // debug output)

            Xpos = x;
            Ypos = y;
                      
        }


        public void Rect(int width, int height, bool filled) // draw rectangle method
        {
            Debug.WriteLine($"Rect called - Width: {width}, Height: {height}, Filled: {filled}"); // debug output

            if (filled)
            {
                SolidBrush brush = new SolidBrush(pen.Color); // brush with pen color
                g.FillRectangle(brush, Xpos, Ypos, width, height); // filled rectangle
                brush.Dispose();// dispose brush
            }
            else
            {
                g.DrawRectangle(pen, Xpos, Ypos, width, height); // rectangle outline
            }

        }


        public void Reset() // reset pen position
        {
            Xpos = 100;
            Ypos = 100;

        }

        public void Set(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void SetColour(int red, int green, int blue)
        {
            throw new NotImplementedException();
        }

        public void Tri(int width, int height, bool filled) // draw triangle method
        {
            Debug.WriteLine($"Tri called - Width: {width}, Height: {height}, Filled: {filled}"); // debug output

            Point[] points =
                { new Point(Xpos, Ypos + height), // bottom-left point
                  new Point(Xpos + (width / 2), Ypos),// top point
                  new Point(Xpos + width, Ypos + height)// bottom-right point
                };

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color)) // brush with pen color
                {
                    g.FillPolygon(brush, points); // filled triangle

                }

            }
            else
            {
                g.DrawPolygon(pen, points); // triangle outline
            }
        }

        public void Tri(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void WriteText(string text) // write text method
        {
            Debug.WriteLine($"WriteText called - Text: {text}"); // debug output

            using (Font font = new Font("Arial", 12)) // font with Arial type and size 12
            {
                using (SolidBrush brush = new SolidBrush(pen.Color)) // brush with pen color
                {
                    g.DrawString(text, font, brush, Xpos, Ypos);// draw text at pen position
                }
            }
        }

        public void ClearCanvas()
        {
            Debug.WriteLine("ClearCanvas called"); // debug output

            g.Clear(Color.White); // wipes previous drawings by filling with white

            Xpos = 100; // reset pen position
            Ypos = 100; // reset pen position
        }
    }
}
 
