using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.componentes
{
    public class TxtBox : TextBox
    {
        public int ConerRadius { get; set; }
        public string BackColorHex { get; set; }

        public TxtBox()
        {
            ConerRadius = 10;
            
            
        }

        private void HexColor()
        {
            
                BackColorHex = BackColorHex.Replace("#", "");

                int r = Convert.ToInt32(BackColorHex.Substring(0, 2), 16);
                int g = Convert.ToInt32(BackColorHex.Substring(2, 2), 16);
                int b = Convert.ToInt32(BackColorHex.Substring(4, 2), 16);

                this.BackColor = System.Drawing.Color.FromArgb(r, g, b);
            
        }

        protected void PaintConerRadius()
        {
            System.Drawing.Drawing2D.GraphicsPath forma = new System.Drawing.Drawing2D.GraphicsPath();
            forma.AddArc(0, 0, ConerRadius, ConerRadius, 180, 90);
            forma.AddArc(Width - ConerRadius, 0, ConerRadius, ConerRadius, 270, 90);
            forma.AddArc(Width - ConerRadius, Height - ConerRadius, ConerRadius, ConerRadius, 0, 90);
            forma.AddArc(0, Height - ConerRadius, ConerRadius, ConerRadius, 90, 90);
            Region = new System.Drawing.Region(forma);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            PaintConerRadius();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            HexColor();
            PaintConerRadius();
        }
    }
}
