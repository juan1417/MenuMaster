using System;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Drawing.Printing;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace Viwe
{
    public partial class frmFacturaMesero : Form
    {
       
        public frmFacturaMesero()
        {
            InitializeComponent();
        }
        public void CreatePdf(string codigoF)
        {
            string filePath = $"../../Facturas/{codigoF}.pdf";
            Document doc = new Document();
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance("../../Resource/logoMenuMaster.png");
            Paragraph txt = new Paragraph(CrearFactura("asdas"));
            imagen.BorderWidth = 0;
            doc.Open();
            doc.AddTitle(@"Menu Master");
            doc.Add(imagen);
            doc.Add(txt);
            doc.Close();
        }
        private string CrearFactura(string codigoF)
        {
            
            return "";
        }
    }
}
