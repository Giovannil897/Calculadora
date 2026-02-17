using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
namespace Calculadora.Formularios
{
    public partial class frmXMLAccess : Form
    {
        
        public frmXMLAccess()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            XElement xml = new XElement("root");

            for (int i = 0; i < dgvPersonas.Rows.Count - 1; i++)
            {
                xml.Add(new XElement("personas",
                        new XAttribute("id", dgvPersonas.Rows[i].Cells[0].Value),
                    new XElement("Nombre", dgvPersonas.Rows[i].Cells[1].Value),
                    new XElement("telefono", dgvPersonas.Rows[i].Cells[2].Value)));
            }
            try
            {
                xml.Save("archivo.xml");
                MessageBox.Show("guardado","sistema",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {

            }
        }
    }
}
