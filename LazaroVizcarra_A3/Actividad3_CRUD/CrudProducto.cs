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
    public partial class CrudProducto : Form
    {
        SqlConnection conexion = new SqlConnection("Server=.\\SQLEXPRESS; Database=Actividad3_CRUD; Integrated Security=True;");
        public CrudProducto()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string consulta = "SELECT * FROM PRODUCTOS";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvProductos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "INSERT INTO PRODUCTOS (nombre, precio, nifProveedor) VALUES (@nombre, @precio, @nifProveedor)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));
                comando.Parameters.AddWithValue("@nifProveedor", txtNifProveedor.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El producto fue agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar. Asegúrate de que el NIF del proveedor exista.\nDetalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                conexion.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "UPDATE PRODUCTOS SET nombre=@nombre, precio=@precio, nifProveedor=@nifProveedor WHERE codigo=@codigo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));
                comando.Parameters.AddWithValue("@nifProveedor", txtNifProveedor.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El producto fue modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string consulta = "DELETE FROM PRODUCTOS WHERE codigo=@codigo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("El producto fue eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
                txtCodigo.Text = fila.Cells["codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["precio"].Value.ToString();
                txtNifProveedor.Text = fila.Cells["nifProveedor"].Value.ToString();
            }
        }
    }
}
