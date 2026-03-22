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
    /// <summary>
    /// Bitmap-backed drawing surface used by the BOOSE commands.
    /// Keeps a pen position(X/Y) and draws outline shapes onto an in-memory bitmap.
    /// </summary>
    public class BenitaAppCanvas : ICanvas
    {
        /// <summary>
        /// Bitmap that all drawings go onto
        /// </summary>      
        Bitmap CanvasBitmap;

        /// <summary>
        /// graphics object for drawing
        /// </summary>
        Graphics g;

        /// <summary>
        /// pen position variables
        /// </summary>
        private int xPos, yPos;
        Pen pen;

        /// <summary>
        /// This creates a new canvas of give pixel size which starts with pen at (0,0),chosen pen color is purple and white background
        /// </summary>
        /// <param name="xsize">bitmap width in pixels</param>
        /// <param name="ysize">bitmap height in pixels</param>
        public BenitaAppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(CanvasBitmap);

            Xpos = 0;
            Ypos = 0;
            pen = new Pen(Color.Purple, 2);
            Pen = pen;

            g.Clear(Color.White);
        }

        /// <summary>
        ///  Current pen X coordinate
        /// </summary>
        public int Xpos { get => xPos; set => xPos = value; }

        /// <summary>
        /// Current pen Y coordinate
        /// </summary>
        public int Ypos { get => yPos; set => yPos = value; }

        /// <summary>
        /// Pen used for drawing
        /// </summary>
        public Pen Pen { get; private set; }

        /// <summary>
        /// Get or set the pen colour using RGB array(0-255) each
        /// </summary>
        /// <exception cref="System.ArgumentException">
        /// Thrown if the value is not a 3 element integer array representing RGB
        /// </exception>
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

        /// <summary>
        /// This method draws a circle that accepts radius. 
        /// </summary>
        /// <param name="radius">radius of the circle in pixels</param>
        /// <param name="filled">whether the circle should be filled</param>
        public void Circle(int radius, bool filled)
        {
            Debug.WriteLine($"Circle called - Radius: {radius}, Filled: {filled}");

            // FIX APPLIED HERE: Subtracting the radius from Xpos and Ypos forces the 
            // circle to be drawn perfectly around the center point, matching the professor's!
            int startX = Xpos - radius;
            int startY = Ypos - radius;

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color))
                {
                    g.FillEllipse(brush, startX, startY, radius * 2, radius * 2);
                }
            }
            else
            {
                var rect = new Rectangle(startX, startY, radius * 2, radius * 2);
                g.DrawEllipse(pen, rect);
            }
        }

        /// <summary>
        /// This method draw a rectangle that accepts width and height.
        /// </summary>
        /// <param name="width">width of the the rectangle in pixels</param>
        /// <param name="height">height of the rectangle in pixels</param>
        /// <param name="filled">whether the rectangle should be filled</param>
        public void Rect(int width, int height, bool filled)
        {
            Debug.WriteLine($"Rect called - Width: {width}, Height: {height}, Filled: {filled}");

            var rect = new Rectangle(Xpos, Ypos, width, height);

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color))
                {
                    g.FillRectangle(brush, rect);
                }
            }
            else
            {
                g.DrawRectangle(pen, rect);
            }
        }

        /// <summary>
        /// This method draws a triangle that accepts width, height.
        /// </summary>
        /// <param name="width">width of the triangle in pixels</param>
        /// <param name="height">height of the triangle in pixels</param>
        /// <param name="filled">whether the triangle should be filled</param>
        public void Tri(int width, int height, bool filled)
        {
            Debug.WriteLine($"Tri called - Width: {width}, Height: {height}, Filled: {filled}");

            Point[] points =
            {
                new Point(Xpos, Ypos + height), // bottom-left point
                new Point(Xpos + (width / 2), Ypos), // top point
                new Point(Xpos + width, Ypos + height) // bottom-right point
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

        /// <summary>
        /// This method clears the background to white keeping pens current position
        /// </summary>
        public void Clear()
        {
            g.Clear(Color.White);
        }

        /// <summary>
        /// This draws a line to (x,y) and updates pen position
        /// </summary>
        /// <param name="x">Destination X pixels</param>
        /// <param name="y">Destination Y pixels</param>
        public void DrawTo(int x, int y)
        {
            Debug.WriteLine($"DrawTo called - From ({Xpos}, {Ypos}) to ({x}, {y})");

            g.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// This method returns the bitmap so the form can paint it
        /// </summary>
        /// <returns></returns>
        public object getBitmap()
        {
            return CanvasBitmap;
        }

        /// <summary>
        /// This method moves the pen to (x,y) without drawing
        /// </summary>
        /// <param name="x">New X pixels</param>
        /// <param name="y">New Y pixels</param>
        public void MoveTo(int x, int y)
        {
            Debug.WriteLine($"MoveTo called - New position: ({x}, {y})");

            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// resets the pen position to (0,0)
        /// </summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
        }

        /// <summary>
        /// This method resizes the bitmap: recreates the bitmap, clear to white, and  reset the pen to (0,0).
        /// </summary>
        /// <param name="width">New bitmap width in pixels</param>
        /// <param name="height">New bitmap height in pixels</param>
        public void Set(int width, int height)
        {
            Debug.WriteLine($"Set called - New size: ({width}, {height})");

            g.Dispose();
            CanvasBitmap.Dispose();

            CanvasBitmap = new Bitmap(width, height);
            g = Graphics.FromImage(CanvasBitmap);
            g.Clear(Color.White);

            Reset();
        }

        /// <summary>
        /// This method sets pen colour method using RGB values (each 0-255)
        /// </summary>
        /// <param name="red">Red component 0-255</param>
        /// <param name="green">Green component 0-255</param>
        /// <param name="blue">Blue component 0-255</param>
        public void SetColour(int red, int green, int blue)
        {
            Pen.Color = Color.FromArgb(red, green, blue);
        }

        /// <summary>
        /// overloaded triangle method without filled parameter
        /// </summary>
        /// <param name="width">width of the triangle in pixels</param>
        /// <param name="height"> height of the triangle in pixels</param>
        public void Tri(int width, int height)
        {
            Tri(width, height, false);
        }

        /// <summary>
        /// overloaded rectangle method without filled parameter
        /// </summary>
        /// <param name="width">width of the rectangle in pixels</param>
        /// <param name="height">height of the rectangle in pixels</param>
        public void Rect(int width, int height)
        {
            Rect(width, height, false);
        }

        /// <summary>
        /// overloaded circle method without filled parameter
        /// </summary>
        /// <param name="radius">radius of the circle in pixels</param>
        public void Circle(int radius)
        {
            Circle(radius, false);
        }

        /// <summary>
        /// // This method writes text onto the canvas at the current pen position using the current pen colour
        /// </summary>
        /// <param name="text">The text to write</param>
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

        /// <summary>
        ///  This clears canvas to white and resets pen position (0,0)
        /// </summary>
        public void ClearCanvas()
        {
            Debug.WriteLine("ClearCanvas called");

            g.Clear(Color.White);

            Xpos = 0;
            Ypos = 0;
        }
    }
}