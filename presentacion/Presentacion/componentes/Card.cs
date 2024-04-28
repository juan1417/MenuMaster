using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Presentacion.componentes
{
    public class Card : Panel
    {
        #region Variables privadas
        private string ColorHexCard;
        #endregion

        #region Variables Publicas
        public string BackColorHex { get { return ColorHexCard; } set { ColorHexCard = value; Update(); } }
        #endregion

        #region Constructor
        public Card() {

        }
        #endregion

        #region Metodos Publicos
        public void ColorHex(string hex )
        {
            if (hex != null)
            {
                hex = hex.Replace("#", "");

                int r = Convert.ToInt32(hex.Substring(0, 2), 16);
                int g = Convert.ToInt32(hex.Substring(2, 2), 16);
                int b = Convert.ToInt32(hex.Substring(4, 2), 16);

                this.BackColor =  Color.FromArgb(r,g,b);
            }
            
            
        }

        public void PaintCard()
        {
            int CornerRadius = 15;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, CornerRadius * 2, CornerRadius * 2, 180, 90);
            path.AddArc(Width - CornerRadius * 2, 0, CornerRadius * 2, CornerRadius * 2, 270, 90);
            path.AddArc(Width - CornerRadius * 2, Height - CornerRadius * 2, CornerRadius * 2, CornerRadius * 2, 0, 90);
            path.AddArc(0, Height - CornerRadius * 2, CornerRadius * 2, CornerRadius * 2, 90, 90);
            path.CloseFigure();

            Region = new Region(path);
        }
        #endregion

        #region Metodos Publicos
        private new void Update()
        {
            ColorHex(BackColorHex);
        }
        
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            PaintCard();
        }
        #endregion

    }
}
