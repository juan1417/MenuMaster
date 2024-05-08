using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Viwe.Properties;

namespace Viwe
{
    public partial class frmMesasMesero : Form
    {
        public frmMesasMesero()
        {
            InitializeComponent();
            Load_Table();
        }

        private void Load_Table()
        {
            int catidadMesas = 9;
            PictureBox[,] Mesas = new PictureBox[3, 3];
            Label[,] txt = new Label[3, 3];
            int count = 0;
            int x = 0;
            int y = 0;
            for (int i = 0; i < 3; i++)
            {
                y = y + 10;
                for (int j = 0; j < 3; j++)
                {
                    x = x + 150;
                    count++;
                    //configuracion del label
                    txt[i , j] = new Label();
                    txt[i , j].Text = $"{count}";
                    txt[i , j].BackColor = Color.Transparent;
                    txt[i , j].Location = new Point(x+43, y+43);
                    txt[i , j].AutoSize = true;
                    //configuracion de las imagenes
                    Mesas[i, j] = new PictureBox();
                    Mesas[i, j].Location = new Point(x, y);
                    Mesas[i, j].Size = new Size(100, 100);
                    Mesas[i, j].BackColor = Color.Transparent;
                    Mesas[i, j].Image = Properties.Resources.Mesa;
                    Mesas[i, j].SizeMode = PictureBoxSizeMode.Zoom;
                    Mesas[i, j].Show();
                    
                    this.panelPrincipal.Controls.Add(Mesas[i,j]);
                    this.panelPrincipal.Controls.Add(txt[i, j]);
                    txt[i, j].BringToFront();
                    txt[i, j].Show();
                }
                y = y + 115;
                x = 0;
            }
        }
    }
}
