using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace BariduleBOOSEapp
{
    internal class BenitaAppCanvas : ICanvas
    {
        Bitmap CanvasBitmap;
        Graphics g;
        private int xPos, yPos; // this shows pen position when drawing
        Pen pen;
        

        public BenitaAppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(CanvasBitmap);
            Xpos = 100;
            Ypos = 100;
            pen = new Pen(Color.Purple, 2);
            g.Clear(Color.White); // filled background with white so it's visible
        }
        public int Xpos { get => xPos; set => xPos = value; }
        public int Ypos { get => yPos; set => yPos = value; }
        public Pen Pen { get; private set; }
        public object PenColour { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void Circle(int radius, bool filled)
        {
            if (filled)
            {
                SolidBrush brush = new SolidBrush(Color.Purple);
                g.FillEllipse(brush, Xpos, Ypos, radius * 2, radius * 2);
                brush.Dispose();
            }
            else
            {
                g.DrawEllipse(pen, Xpos, Ypos, radius * 2, radius * 2);
            }
        }

        public void Clear()
        {
            g.Clear(Color.White); // filled background with white so it's visible
        }

        public void DrawTo(int x, int y)
        {
            g.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        public object getBitmap()
        {
            return CanvasBitmap; // returns the bitmpa to be drawn on the form
        }

        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        
            public void Rect(int width, int height, bool filled)
        {
            if (filled)
            {
                SolidBrush brush = new SolidBrush(pen.Color);
                g.FillRectangle(brush, Xpos, Ypos, width, height);
                brush.Dispose();
            }
            else
            {
                g.DrawRectangle(pen, Xpos, Ypos, width, height);
            }

        }
        

        public void Reset()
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

        public void Tri(int width, int height, bool filled)
        {
            Point[] points =
                { new Point(Xpos, Ypos + height),
                  new Point(Xpos + (width / 2), Ypos),
                  new Point(Xpos + width, Ypos + height)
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

        public void Tri(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void WriteText(string text)
        {
            using (Font font = new Font("Arial", 12))
            {
                using (SolidBrush brush = new SolidBrush(pen.Color))
                {
                    g.DrawString(text, font, brush, Xpos, Ypos);
                }
            }
        }
    }
}
