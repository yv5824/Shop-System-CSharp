using BlApi;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class Prodect : Form
    {
        IBl bl = BlApi.Factory.Get();

        public Prodect()
        {
            InitializeComponent();
        }

        private void Prodect_Load(object sender, EventArgs e)
        {
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBox1.Text);
                var product = bl.Product.GetProductDetails(id);
                MessageBox.Show(product.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.DataSource = bl.Product.GetListedProducts().ToList();
        }
    }
}