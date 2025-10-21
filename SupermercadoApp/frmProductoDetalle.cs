using Npgsql;
using SupermercadoApp.DATOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SupermercadoApp
{
    public partial class frmProductoDetalle : Form
    {
        Datos datos = new Datos();
        int idProducto = -1; // -1 significa nuevo registro
        byte[] imagenBytes = null; // Almacena los bytes de la imagen

        // CONSTRUCTORES
        public frmProductoDetalle()
        {
            InitializeComponent();
            btnGuardar.Text = "Guardar Nuevo";
            CargarProveedores(); // Carga proveedores
        }

        // Constructor para Editar
        public frmProductoDetalle(int id)
        {
            InitializeComponent();
            this.idProducto = id;
            btnGuardar.Text = "Actualizar";
            CargarProveedores(); // Carga proveedores
            CargarDatosProducto(); // Carga datos del producto
        }
        // METODOS DE CARGA
        // Metodo para llenar el ComboBox de Proveedores
        private void CargarProveedores()
        {
            string query = "SELECT id, empresa FROM proveedores ORDER BY empresa";
            DataTable dt = datos.GetDataTable(query);

            if (dt != null)
            {
                cmbProveedor.DataSource = dt;
                cmbProveedor.DisplayMember = "empresa"; // Valor visible
                cmbProveedor.ValueMember = "id"; // Valor interno
            }
        }
        // Metodo para cargar datos en modo editar
        private void CargarDatosProducto()
        {
            string queryTexto = "SELECT * FROM productos WHERE id = @id";
            var parametersTexto = new List<NpgsqlParameter> { new NpgsqlParameter("@id", idProducto) };
            DataTable dt = datos.GetDataTable(queryTexto, parametersTexto);

            if (dt != null && dt.Rows.Count > 0)
            {
                // Asignacion de campos
                txtNombre.Text = dt.Rows[0]["nombre"].ToString();
                txtDescripcion.Text = dt.Rows[0]["marca"].ToString();
                txtPrecio.Text = dt.Rows[0]["precio_unidad"].ToString();
                txtStock.Text = dt.Rows[0]["stock"].ToString();
                cmbProveedor.SelectedValue = Convert.ToInt32(dt.Rows[0]["id_proveedor"]);
                txtCodigo.Text = dt.Rows[0]["codigo"].ToString();
                txtTipo.Text = dt.Rows[0]["tipo"].ToString();
                txtGrupo.Text = dt.Rows[0]["grupo"].ToString();
                txtPeso.Text = dt.Rows[0]["peso"].ToString();
            }

            // Cargar la imagen
            string queryImagen = "SELECT imagen FROM productos WHERE id = @id";
            var parametersImagen = new List<NpgsqlParameter> { new NpgsqlParameter("@id", idProducto) };

            Image imagen = datos.GetImage(queryImagen, parametersImagen);
            if (imagen != null)
            {
                pbImagen.Image = imagen;
                using (var ms = new MemoryStream())
                {
                    imagen.Save(ms, imagen.RawFormat);
                    imagenBytes = ms.ToArray();
                }
            }
        }
        // EVENTOS Y ACCIONES
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal precio; int stock; decimal peso;

            // 1 Validacion de campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Los campos Nombre y Codigo son obligatorios", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus(); return;
            }
            // 2 Validacion de Precio
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("El Precio debe ser un numero", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrecio.Focus(); return;
            }
            // 3 Validacion de Stock
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                MessageBox.Show("El Stock debe ser un numero", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStock.Focus(); return;
            }

            // 4 Validacion de Peso
            if (!decimal.TryParse(txtPeso.Text, out peso) || peso <= 0)
            {
                MessageBox.Show("El Peso debe ser un numero", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPeso.Focus(); return;
            }

            // Preparacion de parametros
            string query;
            var parameters = new List<NpgsqlParameter>
            {
                new NpgsqlParameter("@nombre", txtNombre.Text),
                new NpgsqlParameter("@marca", txtDescripcion.Text),
                new NpgsqlParameter("@precio_unidad", precio),
                new NpgsqlParameter("@stock", stock),
                new NpgsqlParameter("@peso", peso),
                new NpgsqlParameter("@imagen", (object)imagenBytes ?? DBNull.Value),
                new NpgsqlParameter("@id_proveedor", (int)cmbProveedor.SelectedValue),
                new NpgsqlParameter("@codigo", txtCodigo.Text),
                new NpgsqlParameter("@tipo", txtTipo.Text),
                new NpgsqlParameter("@grupo", txtGrupo.Text)
            };

            // Ejecucion
            if (idProducto == -1) // NUEVO
            {
                query = "INSERT INTO productos (nombre, marca, precio_unidad, stock, peso, imagen, id_proveedor, codigo, tipo, grupo) " +
                        "VALUES (@nombre, @marca, @precio_unidad, @stock, @peso, @imagen, @id_proveedor, @codigo, @tipo, @grupo)";
            }
            else // ACTUALIZAR
            {
                query = "UPDATE productos SET nombre = @nombre, marca = @marca, precio_unidad = @precio_unidad, stock = @stock, peso = @peso, imagen = @imagen, id_proveedor = @id_proveedor, codigo = @codigo, tipo = @tipo, grupo = @grupo " +
                        "WHERE id = @id";
                parameters.Add(new NpgsqlParameter("@id", idProducto));
            }

            if (datos.ExecuteQuery(query, parameters))
            {
                string mensaje = (idProducto == -1) ? "Producto guardado" : "Producto actualizado";
                MessageBox.Show(mensaje, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
        // Cargar Imagen
        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de Imagen|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pbImagen.Image = Image.FromFile(ofd.FileName);
                    using (var ms = new MemoryStream())
                    {
                        pbImagen.Image.Save(ms, pbImagen.Image.RawFormat);
                        imagenBytes = ms.ToArray();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmProductoDetalle_Load(object sender, EventArgs e) { }

        private void btnDatosPrueba_Click(object sender, EventArgs e)
        {
            // Objeto para generar números aleatorios
            Random rnd = new Random();
            int num = rnd.Next(100, 999);

            // Nombres aleatorios para las pruebas
            string[] nombres = { "Arroz Integral", "Galletas Saladas", "Cereal Infantil", "Detergente Liquido", "Cafe Tostado" };
            string[] marcas = { "MarcaRapida", "QuickTest", "DemoFood" };
            string[] tipos = { "Abarrotes", "Limpieza", "Gourmet" };
            string[] grupos = { "CajaSeca", "Hogar", "Importado" };

            // Llenar TextBoxes con datos aleatorios y válidos
            txtNombre.Text = nombres[rnd.Next(nombres.Length)] + " Test " + num;
            txtDescripcion.Text = marcas[rnd.Next(marcas.Length)];
            txtPrecio.Text = (rnd.NextDouble() * 50 + 10).ToString("N2"); // Precio entre 10.00 y 60.00
            txtStock.Text = rnd.Next(20, 100).ToString();
            txtCodigo.Text = "PR-" + rnd.Next(10000, 99999).ToString();
            txtTipo.Text = tipos[rnd.Next(tipos.Length)];
            txtGrupo.Text = grupos[rnd.Next(grupos.Length)];
            txtPeso.Text = (rnd.NextDouble() * 2 + 0.1).ToString("N3"); // Peso entre 0.100 y 2.100

            // Selecciona un proveedor aleatorio 
            cmbProveedor.SelectedIndex = rnd.Next(0, cmbProveedor.Items.Count);

        }
    }
}