using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SupermercadoApp.DATOS
{
    internal class Datos
    {
        // Cadena de conexion
        private string connectionString = "Host=localhost;Port=5432;Username=admin;Password=joseluis;Database=Topicos";

        // Metodo para obtener una conexion
        private NpgsqlConnection GetConnection() => new NpgsqlConnection(connectionString);

        // Ejecutar INSERT UPDATE DELETE de forma segura
        public bool ExecuteQuery(string query, List<NpgsqlParameter> parameters)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null) command.Parameters.AddRange(parameters.ToArray());
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar la consulta: " + ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener datos SELECT para la cuadricula
        public DataTable GetDataTable(string query, List<NpgsqlParameter> parameters = null)
        {
            var dt = new DataTable();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var da = new NpgsqlDataAdapter(query, connection))
                    {
                        if (parameters != null) da.SelectCommand.Parameters.AddRange(parameters.ToArray());
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos: " + ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Obtener imagen BYTEA de la BD
        public Image GetImage(string query, List<NpgsqlParameter> parameters)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null) command.Parameters.AddRange(parameters.ToArray());

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])result;

                            using (var ms = new MemoryStream(imageBytes))
                            {
                                return Image.FromStream(ms);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener la imagen: " + ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }
    }
}