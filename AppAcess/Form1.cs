using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data;
using System.IO;

namespace AppAcess
{
    public partial class Form1 : Form
    {

        private string cadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = C:\Users\baupe\OneDrive\Escritorio\BaseDatos.accdb";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("Por favor, ingrese una edad válida.");
                return;
            }

            try
            {
                // Tabla y columnas entre corchetes porque el nombre de la tabla tiene espacios
                string query = "INSERT INTO [Base de Datos] ([Nombre], [Edad]) VALUES (?, ?)";


                using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
                {
                    conexion.Open();
                    using (OleDbCommand comando = new OleDbCommand(query, conexion))
                    {
                        // Añadir parámetros en el mismo orden posicional que los '?' y con tipo explícito
                        comando.Parameters.Add("p1", OleDbType.VarWChar, 100).Value = txtNombre.Text.Trim();
                        comando.Parameters.Add("p2", OleDbType.Integer).Value = edad;

                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Datos guardados correctamente.");
                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show("No se insertaron filas. Comprueba la estructura de la tabla.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Mostrar stack trace ayuda al diagnóstico
                MessageBox.Show("Error al guardar los datos: " + ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }


        public void LimpiarCampos()
        {
            txtEdad.Clear();
            txtNombre.Clear();
            txtNombre.Focus();
        }
    }
}
