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
    public partial class CrudCliente : Form
    {
        SqlConnection conexion = new SqlConnection("Server=.\\SQLEXPRESS; Database=Actividad3_CRUD; Integrated Security=True;");
        public CrudCliente()
        {
            InitializeComponent();
        }

        private void CrudCliente_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string consulta = "SELECT * FROM CLIENTES";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);
                dgvClientes.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                string consulta = "INSERT INTO CLIENTES (nombre, apellidos, fechaNac, tfno) VALUES (@nombre, @apellidos, @fechaNac, @tfno)";
                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                comando.Parameters.AddWithValue("@fechaNac", dtpFecha.Value.Date);
                comando.Parameters.AddWithValue("@tfno", txtTelefono.Text);

                comando.ExecuteNonQuery();

                MessageBox.Show("El usuario fue agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string consulta = "UPDATE CLIENTES SET nombre=@nombre, apellidos=@apellidos, fechaNac=@fechaNac, tfno=@tfno WHERE dni=@dni";
                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@dni", txtDni.Text);
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                comando.Parameters.AddWithValue("@fechaNac", dtpFecha.Value.Date);
                comando.Parameters.AddWithValue("@tfno", txtTelefono.Text);

                comando.ExecuteNonQuery();

                MessageBox.Show("El usuario fue modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string consulta = "DELETE FROM CLIENTES WHERE dni=@dni";
                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@dni", txtDni.Text);

                comando.ExecuteNonQuery();

                MessageBox.Show("El usuario fue eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
                conexion.Close();
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                txtDni.Text = fila.Cells["dni"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtApellidos.Text = fila.Cells["apellidos"].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(fila.Cells["fechaNac"].Value);
                txtTelefono.Text = fila.Cells["tfno"].Value.ToString();
            }
        }
    }
}
