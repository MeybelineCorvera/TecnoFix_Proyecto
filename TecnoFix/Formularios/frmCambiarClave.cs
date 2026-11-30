using System;
using System.Windows.Forms;
using TecnoFix.Clases;
using TecnoFix.Repositorios;

namespace TecnoFix.Formularios
{
    //Formulario hijo MODAL (ShowDialog). Cada usuario cambia SOLO su propia clave.
    //obligatorio = true cuando el administrador le dio una clave temporal: no puede entrar sin cambiarla.
    public partial class frmCambiarClave : Form
    {
        private readonly bool obligatorio;

        public frmCambiarClave() : this(false)
        {
        }

        public frmCambiarClave(bool obligatorio)
        {
            this.obligatorio = obligatorio;
            InitializeComponent();
        }

        private void frmCambiarClave_Load(object sender, EventArgs e)
        {
            if (obligatorio)
            {
                lblAviso.Text = "El administrador le asigno una clave temporal.\nPor seguridad debe cambiarla para continuar.";
                btnCancelar.Text = "Salir";
            }
            else
            {
                lblAviso.Text = "Usuario: " + Sesion.Actual.NombreUser;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string actual = txtActual.Text;
            string nueva = txtNueva.Text;
            string confirmar = txtConfirmar.Text;

            if (actual == "" || nueva == "" || confirmar == "")
            {
                Aviso("Complete los tres campos.");
                return;
            }

            try
            {
                UsuarioRepositorio repo = new UsuarioRepositorio();

                //La clave actual se compara con el hash guardado (igual que en el login)
                if (repo.Validar(Sesion.Actual.NombreUser, actual) == null)
                {
                    Aviso("La clave actual no es correcta.");
                    txtActual.Clear();
                    txtActual.Focus();
                    return;
                }
                if (nueva.Length < 6)
                {
                    Aviso("La clave nueva debe tener al menos 6 caracteres.");
                    txtNueva.Focus();
                    return;
                }
                if (nueva == actual)
                {
                    Aviso("La clave nueva debe ser diferente de la actual.");
                    txtNueva.Focus();
                    return;
                }
                if (nueva != confirmar)
                {
                    Aviso("La confirmacion no coincide con la clave nueva.");
                    txtConfirmar.Clear();
                    txtConfirmar.Focus();
                    return;
                }

                repo.CambiarClave(Sesion.Actual.Id, nueva);   //siempre la del usuario que inicio sesion
                Sesion.Actual.Clave = Seguridad.CalcularHash(nueva);
                Sesion.Actual.DebeCambiarClave = false;

                MessageBox.Show("Su clave se cambio correctamente.", "TecnoFix",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cambiar la clave:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
