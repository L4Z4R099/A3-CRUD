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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void mensajeDeBienvenidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Bienvenido al sistema de gestión de compraventa de calzado! Utilice el menú superior para navegar por las opciones de registro, productos y compras.", "Bienvenida", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void quiénesSomosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Somos una empresa dedicada a la comercialización de calzado para toda la familia. Nos enorgullece ofrecer productos que combinan estilo, confort y la más alta calidad en cada paso.", "¿Quiénes Somos?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void misiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nuestra misión es satisfacer las necesidades de calzado de nuestros clientes brindando excelencia en el servicio, precios competitivos y un catálogo de productos a la vanguardia de la moda.", "Nuestra Misión", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void visiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nuestra visión es consolidarnos como la zapatería líder en la región, siendo reconocidos por nuestra innovación, compromiso con el cliente y el constante crecimiento de nuestras marcas asociadas.", "Nuestra Visión", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void damasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductosDamas ventanaDamas = new ProductosDamas();
            ventanaDamas.Show();
        }

        private void caballerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductosCaballeros ventanaCaballeros = new ProductosCaballeros();
            ventanaCaballeros.Show();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginSeguridad login = new LoginSeguridad();
            login.moduloDestino = "Cliente"; 
            login.ShowDialog(); 
        }

        private void proveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginSeguridad login = new LoginSeguridad();
            login.moduloDestino = "Proveedor";
            login.ShowDialog();
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void productoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            LoginSeguridad login = new LoginSeguridad();
            login.moduloDestino = "Producto";
            login.ShowDialog();
        }

        private void comprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CrudCompra ventanaCompras = new CrudCompra();
            ventanaCompras.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Saliendo del Sistema. ¡Hasta pronto!", "Salir", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Application.Exit();
        }
    }
}
