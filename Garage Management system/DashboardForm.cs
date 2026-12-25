using System;
using System.Windows.Forms;

namespace Garage_Management_system
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            this.btnCustomers.Click += btnCustomers_Click;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (CustomerForm customerForm = new CustomerForm())
            {
                customerForm.ShowDialog();
            }
            this.Show();
        }
    }
}