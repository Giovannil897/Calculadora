using Microsoft.VisualBasic;
using System.Media;

namespace Calculadora.Formularios
{
    public partial class frmTemporizadores : Form
    {
        string alarma1 = "";
        public frmTemporizadores()
        {
            InitializeComponent();
        }

        private void tmrHora_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToLongTimeString();
            if (lblHora.Text == alarma1)
            {
                SoundPlayer player = new SoundPlayer(@"C:\Users\Angel\source\repos\Calculadora\Calculadora\Sonidos\500 caballos de fuerza.wav");
                player.Play();  
            }
        }

        private void alarma1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alarma1 = Interaction.InputBox("Ingrese la Hora ", "Sistema","00:00:00 x.x");

        }
    }
}
