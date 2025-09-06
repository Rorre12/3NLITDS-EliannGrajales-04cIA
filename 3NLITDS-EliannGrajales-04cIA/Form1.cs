using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace _3NLITDS_EliannGrajales_04
{
    public partial class Form1 : Form
    {
        // ErrorProvider para validaciones visuales
        private ErrorProvider errorProvider = new ErrorProvider();

        public Form1()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "¿Seguro que quieres limpiar todos los campos?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                LimpiarCampos();
            }
        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            string nombre = tbnombre.Text.Trim();
            string apellidos = tbapellidos.Text.Trim();
            string telefono = tbtelefono.Text.Trim();
            string estatura = tbestatura.Text.Trim();
            string edad = tbedad.Text.Trim();
            string genero = rbhombre.Checked ? "Masculino" :
                            rbmujer.Checked ? "Femenino" : "No especificado";

            StringBuilder datos = new StringBuilder();
            datos.AppendLine($"Nombre: {nombre}");
            datos.AppendLine($"Apellidos: {apellidos}");
            datos.AppendLine($"Teléfono: {telefono}");
            datos.AppendLine($"Estatura: {estatura}");
            datos.AppendLine($"Edad: {edad}");
            datos.AppendLine($"Género: {genero}");
            datos.AppendLine();

            // Mostrar mensaje
            MessageBox.Show(datos.ToString(), "Valores Guardados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Guardar en archivo TXT
            File.AppendAllText("Registros.txt", datos.ToString(), Encoding.UTF8);

            LimpiarCampos();
        }

        private bool ValidarCampos()
        {
            bool valido = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(tbnombre.Text))
            {
                errorProvider.SetError(tbnombre, "El nombre es obligatorio");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(tbapellidos.Text))
            {
                errorProvider.SetError(tbapellidos, "Los apellidos son obligatorios");
                valido = false;
            }

            if (!long.TryParse(tbtelefono.Text, out _))
            {
                errorProvider.SetError(tbtelefono, "Teléfono inválido (solo números)");
                valido = false;
            }

            if (!int.TryParse(tbedad.Text, out int edad) || edad <= 0)
            {
                errorProvider.SetError(tbedad, "Edad inválida");
                valido = false;
            }

            if (!float.TryParse(tbestatura.Text, out _))
            {
                errorProvider.SetError(tbestatura, "Estatura inválida (usa números)");
                valido = false;
            }

            return valido;
        }

        private void LimpiarCampos()
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbtelefono.Clear();
            tbestatura.Clear();
            tbedad.Clear();
            rbhombre.Checked = false;
            rbmujer.Checked = false;
            errorProvider.Clear();
        }

        private void btnVerRegistros_Click(object sender, EventArgs e)
        {
            if (File.Exists("Registros.txt"))
            {
                string contenido = File.ReadAllText("Registros.txt", Encoding.UTF8);
                MessageBox.Show(contenido, "Registros Guardados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No hay registros guardados aún.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Botón adicional para ver registros guardados

    }
}
