// Formulario para selección de opciones de envío express
using P3_U3_POO;
using System;
using System.Windows.Forms;

namespace p3_u3_POO
{
    public partial class ExpressForm : Form
    {
        public Envio EnvioElegido { get; private set; } // Propiedad para almacenar elección

        public ExpressForm()
        {
            InitializeComponent(); // Inicializa formulario
        }

        // Evento clic botón confirmar, guarda opción seleccionada y cierra formulario
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (opcion1.Checked)
                EnvioElegido = new EnvioExpress(1);
            else if (opcion2.Checked)
                EnvioElegido = new EnvioExpress(2);

            this.DialogResult = DialogResult.OK; // Indica que formulario cerró con OK
            this.Close();
        }
    }
}
