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
        String texto = "";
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
        private void tssEditor_Click(object sender, EventArgs e)
        {
            string[] palabras = texto.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            string[] parrafos = texto.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            MessageBox.Show("estadisticas: \nPalabras: " + palabras.Length.ToString() + "\nletras: " + texto.Length.ToString()
                + "\nParrafo: " + parrafos.Length.ToString());

        }

        private void tssEditor_TextChanged(object sender, EventArgs e)
        {
            texto = rtbEditor.Text;
            String[] palabras = texto.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            tssEditor.Text = palabras.Length.ToString() + " palabras";
        }

        private void rtbEditor_TextChanged(object sender, EventArgs e)
        {
            texto = rtbEditor.Text;
            String[] palabras = texto.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            tssEditor.Text = palabras.Length.ToString() + " palabras";
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ftdEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.Font = ftdEditor.Font;
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (crdEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.ForeColor = crdEditor.Color;
            }
        }
    }
}
