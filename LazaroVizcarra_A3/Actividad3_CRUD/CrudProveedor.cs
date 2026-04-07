using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Actividad3_CRUD
{
    public partial class CrudProveedor : Form
    {
        SqlConnection conexion = new SqlConnection("Server=.\\SQLEXPRESS; Database=Actividad3_CRUD; Integrated Security=True;");
        public CrudProveedor()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string consulta = "SELECT * FROM PROVEEDORES";
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dgvProveedores.DataSource = tabla;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "INSERT INTO PROVEEDORES (nombre, direccion) VALUES (@nombre, @direccion)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@direccion", txtDireccion.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El proveedor fue agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
                conexion.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "UPDATE PROVEEDORES SET nombre=@nombre, direccion=@direccion WHERE nif=@nif";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nif", txtNif.Text);
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@direccion", txtDireccion.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El proveedor fue modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
                conexion.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "DELETE FROM PROVEEDORES WHERE nif=@nif";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nif", txtNif.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El proveedor fue eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
                conexion.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProveedores.Rows[e.RowIndex];

                txtNif.Text = fila.Cells["nif"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtDireccion.Text = fila.Cells["direccion"].Value.ToString();
            }
        }
    }
}
