using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class frmContador : Form
    {
        int numero = 0;
        public frmContador()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            trbVelocidad.Enabled = true;
            tmrContador.Interval = trbVelocidad.Value * 200;
            tmrContador.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tmrContador.Enabled = false;
            trbVelocidad.Enabled = false;
        }

        private void tmrContador_Tick(object sender, EventArgs e)
        {
            numero++;
            lblCuenta.Text = numero.ToString();
        }

        private void trbVelocidad_Scroll(object sender, EventArgs e)
        {
            tmrContador.Interval = trbVelocidad.Value * 200;
        }
    }
}
