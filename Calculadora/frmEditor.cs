using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
namespace Calculadora
{
    public partial class frmEditor : Form
    {
        Boolean saved = false;
        String path = "";
        public frmEditor()
        {
            InitializeComponent();
        }
        private void guardar()
        {
            
        }
        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofpeditor.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(ofpeditor.FileName))
                {
                    path = ofpeditor.FileName;
                    rtbEditor.Text = File.ReadAllText(ofpeditor.FileName);
                }
            }
        }
        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saved == false)
            {
                saved = true;
                guardar();
            }
            else
            {
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtbEditor);
                }
            }
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sfdEditor.ShowDialog() == DialogResult.OK)
            {
                path = sfdEditor.FileName;
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtbEditor.Text);
                }
            }
        }

        private void nuvoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();
            path = "";
            saved = false;
        }
    }
}
