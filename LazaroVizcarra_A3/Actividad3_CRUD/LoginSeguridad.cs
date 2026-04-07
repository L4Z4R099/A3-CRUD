using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public partial class LoginSeguridad : Form
    {
        public LoginSeguridad()
        {
            InitializeComponent();
        }

        public string moduloDestino = "";

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtClave.Text == "admin123")
            {
                MessageBox.Show("Acceso concedido a la Base de Datos.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (moduloDestino == "Cliente")
                {
                    CrudCliente ventana = new CrudCliente();
                    ventana.Show();
                }
                else if (moduloDestino == "Proveedor")
                {
                    CrudProveedor ventana = new CrudProveedor();
                    ventana.Show();
                }
                else if (moduloDestino == "Producto")
                {
                    CrudProducto ventana = new CrudProducto();
                    ventana.Show();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta. Acceso denegado.", "Error de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
            }
        }
    }
}
