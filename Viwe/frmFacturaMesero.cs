using System;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Drawing;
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
            doc.Open();
            doc.Add(new Paragraph("This is a sample invoice."));
            doc.Close();
        }

    }
}
