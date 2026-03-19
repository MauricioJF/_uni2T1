using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace _uni2T1
{
    public partial class FrmProductos : Form
    {
        private List<Producto> listaProductos = new List<Producto>();
        private readonly string carpetaDatos = Path.Combine(Application.StartupPath, "Datos");
        private readonly string archivoJson;
        private readonly string archivoTexto;
        private readonly string archivoBinario;

        public FrmProductos()
        {
            InitializeComponent();
            archivoJson = Path.Combine(carpetaDatos, "productos.json");
            archivoTexto = Path.Combine(carpetaDatos, "productos.txt");
            archivoBinario = Path.Combine(carpetaDatos, "productos.dat");
            CrearCarpetaSiNoExiste();
            CargarDesdeJson();
            MostrarDatos();
        }

        private void CrearCarpetaSiNoExiste()
        {
            if (!Directory.Exists(carpetaDatos))
            {
                Directory.CreateDirectory(carpetaDatos);
            }
        }

        private void MostrarDatos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaProductos.ToList();
        }

        private void CargarDesdeJson()
        {
            if (File.Exists(archivoJson))
            {
                using (FileStream fs = new FileStream(archivoJson, FileMode.Open, FileAccess.Read))
                {
                    var datos = JsonSerializer.Deserialize<List<Producto>>(fs);
                    if (datos != null) listaProductos = datos;
                }
            }
        }

       
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return false;
            }
            return true;
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int id = int.Parse(txtId.Text);
            if (listaProductos.Any(p => p.Id == id))
            {
                MessageBox.Show("Ya existe un producto con ese Id.");
                return;
            }

            Producto nuevo = ObtenerProductoDesdeFormulario();
            listaProductos.Add(nuevo);

            GuardarEnJson();
            MostrarDatos();
            LimpiarCampos();

            MessageBox.Show("Producto agregado correctamente.");
        }

        private Producto ObtenerProductoDesdeFormulario()
        {
            return new Producto
            {
                Id = int.Parse(txtId.Text),
                Nombre = txtNombre.Text,
                Precio = decimal.Parse(txtPrecio.Text),
                Cantidad = int.Parse(txtCantidad.Text)
            };
        }

        private void GuardarEnJson()
        {
            using (FileStream fs = new FileStream(archivoJson, FileMode.Create, FileAccess.Write))
            {
                JsonSerializer.Serialize(fs, listaProductos, new JsonSerializerOptions { WriteIndented = true });
            }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtId.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream(archivoTexto, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.WriteLine("--- REPORTE DE INVENTARIO ---");
                writer.WriteLine($"Fecha: {DateTime.Now}");
                writer.WriteLine("----------------------------");
                foreach (var p in listaProductos)
                {
                    writer.WriteLine($"ID: {p.Id} | Producto: {p.Nombre} | Precio: ${p.Precio} | Stock: {p.Cantidad}");
                }
            }
            MessageBox.Show("¡Reporte de texto generado con éxito!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream(archivoBinario, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(listaProductos.Count); 
                    foreach (var p in listaProductos)
                {
                    writer.Write(p.Id);
                    writer.Write(p.Nombre);
                    writer.Write((double)p.Precio);
                    writer.Write(p.Cantidad);
                }
            }
            MessageBox.Show("Respaldo binario creado correctamente.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            using (MemoryStream ms = new MemoryStream())
            {
                string json = JsonSerializer.Serialize(listaProductos, new JsonSerializerOptions { WriteIndented = true });
                byte[] info = Encoding.UTF8.GetBytes(json);
                ms.Write(info, 0, info.Length);
                ms.Position = 0; 

                using (StreamReader reader = new StreamReader(ms))
                {
                    
                    rtbVistsaPrevia.Text = reader.ReadToEnd(); 
                }
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
                txtId.Text = fila.Cells["Id"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value?.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value?.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Por favor, ingresa el ID del producto que deseas eliminar.");
                return;
            }

            int id = int.Parse(txtId.Text);
            Producto existente = listaProductos.FirstOrDefault(p => p.Id == id);

            if (existente == null)
            {
                MessageBox.Show("El producto no existe.");
                return;
            }

            listaProductos.Remove(existente);
            GuardarEnJson();
            MostrarDatos();
            LimpiarCampos();
            MessageBox.Show("Producto eliminado.");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int id = int.Parse(txtId.Text);
            
            Producto existente = listaProductos.FirstOrDefault(p => p.Id == id);

            if (existente == null)
            {
                MessageBox.Show("No se encontró un producto con ese ID para editar.");
                return;
            }

       
            existente.Nombre = txtNombre.Text;
            existente.Precio = decimal.Parse(txtPrecio.Text);
            existente.Cantidad = int.Parse(txtCantidad.Text);

            GuardarEnJson();
            MostrarDatos();
            LimpiarCampos();
            MessageBox.Show("Producto editado correctamente.");
        }
    }
}