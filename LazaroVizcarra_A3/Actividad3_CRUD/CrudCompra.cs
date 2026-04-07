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
    public partial class CrudCompra : Form
    {
        SqlConnection conexion = new SqlConnection("Server=.\\SQLEXPRESS; Database=Actividad3_CRUD; Integrated Security=True;");
        public CrudCompra()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string consulta = "SELECT * FROM COMPRAS";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvCompras.DataSource = tabla;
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
                string consulta = "INSERT INTO COMPRAS (dniCliente, codProducto) VALUES (@dni, @cod)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@dni", txtDniCliente.Text);
                comando.Parameters.AddWithValue("@cod", txtCodProducto.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("La compra fue registrada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error. Verifica que el Cliente y el Producto existan.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                conexion.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "UPDATE COMPRAS SET codProducto=@cod WHERE dniCliente=@dni";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@dni", txtDniCliente.Text);
                comando.Parameters.AddWithValue("@cod", txtCodProducto.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("La compra fue modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string consulta = "DELETE FROM COMPRAS WHERE dniCliente=@dni AND codProducto=@cod";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@dni", txtDniCliente.Text);
                comando.Parameters.AddWithValue("@cod", txtCodProducto.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("La compra fue eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void dgvCompras_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCompras.Rows[e.RowIndex];
                txtDniCliente.Text = fila.Cells["dniCliente"].Value.ToString();
                txtCodProducto.Text = fila.Cells["codProducto"].Value.ToString();
            }
        }
    }
}
