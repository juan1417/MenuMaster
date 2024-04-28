using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.componentes
{
    public class Boton: Button
    {
        public int ConerRadius { get; set; }
        

        public Boton()
        {
            ConerRadius = 10;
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
    }
}
