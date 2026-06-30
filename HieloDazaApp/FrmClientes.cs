using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HieloDazaApp.Models;
using HieloDazaApp.Data;

namespace HieloDazaApp
{
    public partial class FrmClientes : Form
    {
        private int idCliente = 0;
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();

            cliente.Nombre = txtNombre.Text;
            cliente.Apellido = txtApellido.Text;
            cliente.CI = txtCI.Text;
            cliente.Telefono = txtTelefono.Text;
            cliente.Direccion = txtDireccion.Text;

            ClienteDAO dao = new ClienteDAO();

            if (dao.Guardar(cliente))
            {
                MessageBox.Show("Cliente registrado correctamente.");
                LimpiarCampos();
                CargarClientes();
            }
            else
            {
                MessageBox.Show("Error al guardar.");
            }
        }
        private void CargarClientes()
        {
            ClienteDAO dao = new ClienteDAO();

            dgvClientes.DataSource = dao.Listar();
        }
        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idCliente = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdCliente"].Value);

                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtApellido.Text = dgvClientes.Rows[e.RowIndex].Cells["Apellido"].Value.ToString();
                txtCI.Text = dgvClientes.Rows[e.RowIndex].Cells["CI"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
                txtDireccion.Text = dgvClientes.Rows[e.RowIndex].Cells["Direccion"].Value.ToString();
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();

            cliente.IdCliente = idCliente;
            cliente.Nombre = txtNombre.Text;
            cliente.Apellido = txtApellido.Text;
            cliente.CI = txtCI.Text;
            cliente.Telefono = txtTelefono.Text;
            cliente.Direccion = txtDireccion.Text;

            ClienteDAO dao = new ClienteDAO();

            if (dao.Editar(cliente))
            {
                MessageBox.Show("Cliente actualizado correctamente.");

                LimpiarCampos();
                CargarClientes();
            }
            else
            {
                MessageBox.Show("Error al actualizar.");
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de eliminar este cliente?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                ClienteDAO dao = new ClienteDAO();

                if (dao.Eliminar(idCliente))
                {
                    MessageBox.Show("Cliente eliminado correctamente.");

                    LimpiarCampos();
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("Error al eliminar.");
                }
            }

        }
        private void LimpiarCampos()
        {
            idCliente = 0;

            txtNombre.Clear();
            txtApellido.Clear();
            txtCI.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();

            txtNombre.Focus();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            ClienteDAO dao = new ClienteDAO();

            dgvClientes.DataSource = dao.Buscar(txtBuscar.Text);
        }
    }
}
