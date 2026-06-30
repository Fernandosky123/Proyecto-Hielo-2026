using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HieloDazaApp
{
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            // Cargar categorías
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.AddRange(new string[] { "Lácteos", "Carnes", "Verduras", "Frutas", "Bebidas", "Otros" });
            cmbCategoria.SelectedIndex = 0; // opcional

            // Cargar unidades
            cmbUnidad.Items.Clear();
            cmbUnidad.Items.AddRange(new string[] { "Kg" });
            cmbUnidad.SelectedIndex = 0;

            // Cargar estados
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "Activo", "Inactivo" });
            cmbEstado.SelectedIndex = 0;
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.Title = "Seleccionar imagen para el producto";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                picFoto.Image = Image.FromFile(openFileDialog1.FileName);
            }

        }
        private List<Producto> listaProductos = new List<Producto>();
        private int currentId = 1;
    }
}
