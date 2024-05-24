using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Viwe.controles
{
    public class MNButton : Button
    {
        #region variables privadas
        private int borderSize = 0;
        private int borderRadius = 40;
        private Color borderColor = Color.White;
        private string text = "";

        #endregion

        #region variables publicas
        public int BorderSize { get => borderSize; set => borderSize = value; }
        public int BorderRadius { get => borderRadius; set => borderRadius = value; }
        public Color BorderColor { get => borderColor; set => borderColor = value; }
        public override string Text { get => text; set => text = value; }
        #endregion

        #region construtores    
        public MNButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(150, 40);
            this.BackColor = Color.MediumSlateBlue;
            this.ForeColor = Color.DarkSlateBlue;
        }
        #endregion

        #region metodos
        private GraphicsPath Figura(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Width-radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height-radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rectSurface = new RectangleF(0,0,this.Width, this.Height);
            RectangleF rectBorder = new  RectangleF(1,1, this.Width-0.8f, this.Height-1);

            if (borderRadius > 2)
            {
                using (GraphicsPath pathSurface = Figura(rectSurface, borderRadius))
                using (GraphicsPath pathBoder = Figura(rectBorder, borderRadius-1F))
                using (Pen penSurface = new Pen(this.Parent.BackColor, 2))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Inset;
                    this.Region = new Region(pathSurface);
                    pevent.Graphics.DrawPath(penSurface, pathSurface);

                    if (borderSize >= 1)
                        pevent.Graphics.DrawPath(penBorder, pathBoder);
                }
            }
            else
            {
                this.Region = new Region(rectSurface);
                if(borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        penBorder.Alignment = PenAlignment.Inset;
                        pevent.Graphics.DrawRectangle(penBorder, 0, 0, this.Width-1, this.Height-1);
                    }
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.Parent.BackColorChanged += new EventHandler(ContainerBackColorChanged);
        }

        private void ContainerBackColorChanged(object sender, EventArgs e)
        {
            if(this.DesignMode)
                this.Invalidate();
        }
        #endregion

    }
}
