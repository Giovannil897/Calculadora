using Calculadora.Formularios;

namespace Calculadora
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void calculadoraSimpleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Calculadora calculadora = new Calculadora();
            calculadora.Show();
        }

        private void burbujaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Burbuja burb = new Burbuja();
            burb.Show();
        }

        private void registroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Registro reg = new Registro();
            reg.Show();
        }

        private void relojToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTemporizadores rel = new frmTemporizadores();
            rel.Show();
        }

        private void editorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditor edit = new frmEditor();
            edit.Show();
        }

        private void contadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmContador cont = new frmContador();
            cont.Show();
        }

        private void xmlDirectorioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmXMLAccess xmlac = new frmXMLAccess();
            xmlac.Show();
        }
    }
}
