using Npgsql;
using SupermercadoApp.DATOS;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;

namespace SupermercadoApp
{
    public partial class frmProductos : Form
    {
        Datos datos = new Datos();

        // CONSTRUCTORES
        public frmProductos()
        {
            InitializeComponent();
            this.Text = "Gestion de Productos";
        }

        // CARGA DE DATOS
        private void frmProductos_Load(object sender, EventArgs e) { CargarProductos(); }
        private void frmProductos_Activated(object sender, EventArgs e) { CargarProductos(); }

        private void CargarProductos()
        {
            string query = "SELECT id, nombre, marca, precio_unidad, stock FROM productos ORDER BY id";
            var dt = datos.GetDataTable(query);

            if (dt != null)
            {
                dgvProductos.DataSource = dt;

                // Aplicar formato
                if (dgvProductos.Columns.Contains("precio_unidad"))
                {
                    dgvProductos.Columns["precio_unidad"].DefaultCellStyle.Format = "C2";
                    dgvProductos.Columns["precio_unidad"].HeaderText = "Precio";
                }
                if (dgvProductos.Columns.Contains("marca")) dgvProductos.Columns["marca"].HeaderText = "Marca";
            }
        }

        // BUSQUEDA Y ACCIONES
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Consulta de busqueda: ID exacto o Nombre que empieza por
            string query = "SELECT id, nombre, marca, precio_unidad, stock FROM productos " +
                           "WHERE CAST(id AS TEXT) = @filtroExacto OR nombre ILIKE @filtroInicio " +
                           "ORDER BY id";

            // Parametros para la busqueda segura
            var parameters = new List<NpgsqlParameter>
            {
                new NpgsqlParameter("@filtroExacto", txtBuscar.Text),
                new NpgsqlParameter("@filtroInicio", txtBuscar.Text + "%")
            };

            var dt = datos.GetDataTable(query, parameters);
            if (dt != null) dgvProductos.DataSource = dt;
        }

        private void tsbNuevo_Click(object sender, EventArgs e)
        {
            frmProductoDetalle frm = new frmProductoDetalle();
            frm.ShowDialog();
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) { MessageBox.Show("Seleccione un producto para editar"); return; }

            int idSeleccionado = Convert.ToInt32(dgvProductos.CurrentRow.Cells["id"].Value);
            frmProductoDetalle frm = new frmProductoDetalle(idSeleccionado);
            frm.ShowDialog();
        }

        private void tsbEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) { MessageBox.Show("Seleccione un producto para eliminar"); return; }

            if (MessageBox.Show("Desea eliminar este producto", "Confirmar Eliminacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idSeleccionado = Convert.ToInt32(dgvProductos.CurrentRow.Cells["id"].Value);
                string query = "DELETE FROM productos WHERE id = @id";

                var parameters = new List<NpgsqlParameter> { new NpgsqlParameter("@id", idSeleccionado) };

                if (datos.ExecuteQuery(query, parameters))
                {
                    MessageBox.Show("Producto eliminado", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e) { CargarProductos(); } // Boton Refrescar
    }
}