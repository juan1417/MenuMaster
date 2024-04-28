using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LogicaNegocio
{
    static public class ClsFormsLn
    {

        static public void abrirFormHijo(Form formHijo, Panel PanelPrincipal)
        {
            if (PanelPrincipal.Controls.Count > 0)
                PanelPrincipal.Controls.RemoveAt(0);
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.TopLevel = false;
            Form fh = formHijo as Form;
            fh.Dock = DockStyle.Fill;
            PanelPrincipal.Controls.Add(fh);
            PanelPrincipal.Tag = fh;
            fh.Show();
        }

        static public void ColorHex(Form form, string hex = "FFFFFF")
        {
          
            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);

            form.BackColor = Color.FromArgb(r, g, b);
        }


    }
}
