using P3_U3_POO;
using System;
using System.Windows.Forms;

namespace p3_u3_POO
{
    public partial class Form1 : Form
    {
        Envio eleccionEnvio = null; // Variable para almacenar el tipo de envío elegido

        public Form1()
        {
            InitializeComponent(); // Inicializa componentes del formulario
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Evento cuando el formulario carga, no se usa en este código
        }

        // Evento clic del botón para enviar la orden
        private void btnEnviarOrden_Click(object sender, EventArgs e)
        {
            // Verifica si se seleccionó envío regular
            if (rbtnRegular.Checked)
            {
                using (RegularForm rf = new RegularForm()) // Crea formulario para selección regular
                {
                    if (rf.ShowDialog() == DialogResult.OK) // Si se confirma opción en el formulario
                    {
                        eleccionEnvio = rf.EnvioElegido; // Guarda la elección del envío
                        ShowSummary(); // Muestra resumen en formulario principal
                    }
                }
            }
            else if (rbtnExpress.Checked) // Si se eligió envío express
            {
                using (ExpressForm rf = new ExpressForm()) // Crea formulario para selección express
                {
                    if (rf.ShowDialog() == DialogResult.OK)
                    {
                        eleccionEnvio = rf.EnvioElegido;
                        ShowSummary();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a type"); // Mensaje si no se seleccionó tipo
            }
        }

        // Método para mostrar resumen de la orden con cálculo de total incluido tarifa envío
        private void ShowSummary()
        {
            if (eleccionEnvio == null) return; // Si no hay elección, sale

            string product = txtProducto.Text; // Nombre del producto
            int qty = int.Parse(txtCantidad.Text); // Cantidad ingresada
            double price = double.Parse(txtPrecio.Text); // Precio unitario

            double productTotal = qty * price; // Precio por cantidad
            double total = productTotal + eleccionEnvio.Tarifa; // Total con costo envío

            // Mostrar resumen en etiqueta
            lblOrden.Text = $"producto: {product}\n" + $"Cantidad: {qty}\n" +
                $"Precio unitario: ${price}\n" + $"Total de productos: ${productTotal}\n" +
                $"Tipo de envio: {eleccionEnvio.Tipo} - ${eleccionEnvio.Tarifa}\n" +
                $"TOTAL A PAGAR = ${total}";
        }

        // Evento clic para finalizar la orden, verifica que se haya seleccionado envío
        private void btnSelectEnvio_Click(object sender, EventArgs e)
        {
            if (eleccionEnvio == null)
            {
                MessageBox.Show("[translate:Por favor seleccione una opcion de envio antes de finalizar la orden.]");
                return;
            }
            MessageBox.Show("✔ Su pedido ha sido realizado!", "Orden confirmada");
        }

        // Evento clic para cancelar la orden y limpiar campos
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtProducto.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            rbtnRegular.Checked = false;
            rbtnExpress.Checked = false;
            lblOrden.Text = "";
            eleccionEnvio = null; // Limpia la elección de envío
        }
    }
}
