using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace practicat4
{
  
    public partial class Form1 : Form
    {
        //int[] codigo = new int[100];
        //string[] nombre = new string[100];
        //int[] cantidad = new int[100];
        //double[] precio = new double[100];
        //int indice = 0;
        Producto[] productos = new Producto[100];
        int contador = 0;


        public Form1()
        {
            InitializeComponent();

           


        }

        void Mostrar()
        {
            dgvMostrarProductos.Rows.Clear();
            for (int i = 0; i < contador; i++)
            {
                dgvMostrarProductos.Rows.Add(
                    productos[i].Codigo,
                    productos[i].Nombre,
                    productos[i].Cantidad,
                    productos[i].Precio,
                    productos[i].Total
                );
            }
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {

            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtCantidad.Text == "" || txtPrecio.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }
            productos[contador] = new Producto
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Cantidad = int.Parse(txtCantidad.Text),
                Precio = decimal.Parse(txtPrecio.Text)
            };
            contador++;
            Mostrar();

           



        }

        private void dtgvMostrarProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = e.RowIndex;
            if (fila >= 0)
            {
                txtCodigo.Text = dgvMostrarProductos.Rows[fila].Cells[0].Value.ToString();
                txtNombre.Text = dgvMostrarProductos.Rows[fila].Cells[1].Value.ToString();
                txtCantidad.Text = dgvMostrarProductos.Rows[fila].Cells[2].Value.ToString();
                txtPrecio.Text = dgvMostrarProductos.Rows[fila].Cells[3].Value.ToString();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();
            dgvMostrarProductos.Rows.Clear();
            for (int i = 0; i < contador; i++)
            {
                if (productos[i].Nombre.ToLower().Contains(filtro)
                || productos[i].Codigo.ToLower().Contains(filtro))
                {
                    dgvMostrarProductos.Rows.Add(
                        productos[i].Codigo,
                        productos[i].Nombre,
                        productos[i].Cantidad,
                        productos[i].Precio,
                        productos[i].Total
                    );
                }
            }
            txtBuscar.Clear();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string cod = txtCodigo.Text;
            for (int i = 0; i < contador; i++)
            {
                if (productos[i].Codigo == cod)
                {
                    productos[i].Nombre = txtNombre.Text;
                    productos[i].Cantidad = int.Parse(txtCantidad.Text);
                    productos[i].Precio = decimal.Parse(txtPrecio.Text);
                    Mostrar();
                    return;
                }
              
            }
            MessageBox.Show("No encontrado");
           
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string cod = txtCodigo.Text;
            for (int i = 0; i < contador; i++)
            {
                if (productos[i].Codigo == cod)
                {
                    for (int j = i; j < contador - 1; j++)
                    {
                        productos[j] = productos[j + 1];
                    }
                    productos[contador - 1] = null;
                    contador--;
                    Mostrar();
                    return;
                }
             
            }
            MessageBox.Show("No encontrado");
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < contador - 1; i++)
            {
                for (int j = 0; j < contador - i - 1; j++)//se resta -i para no comparar hasta el final, ya que en la pasada del i el elemento mas grande ya quedo en el final
                {
                    if (string.Compare(productos[j].Nombre, productos[j + 1].Nombre) > 0)//el primero va despues del 2do por el >0
                    {
                        var aux = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = aux;
                    }
                }
            }
            Mostrar();
        }

        private void dgvMostrarProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = e.RowIndex;

            if (fila >= 0)
            {
                txtCodigo.Text = dgvMostrarProductos.Rows[fila].Cells[0].Value.ToString();
                txtNombre.Text = dgvMostrarProductos.Rows[fila].Cells[1].Value.ToString();
                txtCantidad.Text = dgvMostrarProductos.Rows[fila].Cells[2].Value.ToString();
                txtPrecio.Text = dgvMostrarProductos.Rows[fila].Cells[3].Value.ToString();
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            Mostrar();
        }
    }
}
