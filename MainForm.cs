using System;
using System.Windows.Forms;

namespace AgroBadia
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cambios guardados.");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOtrasObs_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Abrir: Otras observaciones...");
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enviar...");
        }

        private void btnNavLeft_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Navegar izquierda.");
        }

        private void btnNavRight_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Navegar derecha.");
        }

        private void txtCajaUbic_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCalle_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCalle_Click(object sender, EventArgs e)
        {

        }

        private void lblTunel_Click(object sender, EventArgs e)
        {

        }

        private void lblLiquidFecha_Click(object sender, EventArgs e)
        {

        }

        private void lblPend_Click(object sender, EventArgs e)
        {

        }

        private void lblEntradas_Click(object sender, EventArgs e)
        {

        }

        private void lblPlacaControl_Click(object sender, EventArgs e)
        {

        }

        private void lblPesada_Click(object sender, EventArgs e)
        {

        }

        private void lblCertificacion_Click(object sender, EventArgs e)
        {

        }

        private void groupEntrega_Enter(object sender, EventArgs e)
        {

        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
