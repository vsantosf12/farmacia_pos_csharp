using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector; // No olvides agregar esta línea

namespace farmacia_pos
{
    public partial class frmCategories : Form
    {
        public frmCategories()
        {
            InitializeComponent();
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            // 2. Agrega la llamada a nuestro método aquí
            LoadCategories();
        }

        // 1. Pega todo el método LoadCategories aquí
        private void LoadCategories()
        {
            var dt = new DataTable();
            try
            {
                using (var connection = DBConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT id, name, active FROM categories ORDER BY name;";

                    using (var adapter = new MySqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvCategories.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las categorías: {ex.Message}", "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}