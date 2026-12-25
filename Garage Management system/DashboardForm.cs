using Garage_Management_system.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Garage_Management_system
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

        }
        


private void TestDatabaseConnection()
    {
        try
        {
            using (var connection = Database.GetConnection())
            {
                connection.Open();

                MessageBox.Show(
                    "Database connected successfully!",
                    "Connection Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Database connection failed: " + ex.Message,
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }


    private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void dgvRecentServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
