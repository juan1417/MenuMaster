using Entidades;
using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Viwe.controles;

namespace Viwe
{
    public partial class frmMenuMesero : Form
    {
        ClsMenus Menu = null;
        ClsMenuLn MenuLn = new ClsMenuLn();
        public frmMenuMesero()
        {
            InitializeComponent();
            LoadMenu();
        }

        private void LoadMenu()
        {
            Menu = new ClsMenus();
            if (flpComida.Controls.Count > 1)
                flpComida.Controls.Clear();
            MenuLn.IndexMenu(ref Menu);
            cardMenu[] card = new cardMenu[Menu.DtResultado.Rows.Count];
            for (int i = 0; i < card.Length; i++)
            {
                card[i] = new cardMenu();
                card[i].Titulo.Text = Menu.DtResultado.Rows[i]["NombreM"].ToString();
                card[i].imgM.Image = Image.FromFile($"../../Resources/{Menu.DtResultado.Rows[i]["ImgM"].ToString()}");
                card[i].Margin = new Padding(25);
                card[i].descipcion = Menu.DtResultado.Rows[i]["Descripcion"].ToString();
                card[i].precio = double.Parse(Menu.DtResultado.Rows[i]["Precio"].ToString());
                flpComida.Controls.Add(card[i]);
                card[i].Show();
            }
        }

        private void flpComida_AutoSizeChanged(object sender, EventArgs e)
        {
            LoadMenu();
        }
    }
}
