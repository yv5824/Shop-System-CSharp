using BlApi;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class manager : Form
    {
        IBl bl = BlApi.Factory.Get();

        public manager()
        {
            InitializeComponent();
        }

        private void manager_Load(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (double.TryParse(txtPrice.Text, out double price))
            {
                try
                {
                    BO.Product p = new BO.Product
                    {
                        Name = txtName.Text,
                        Price = price
                    };
                    bl.Product.AddProduct(p);
                    MessageBox.Show("המוצר נוסף בהצלחה");
                    txtName.Clear();
                    txtPrice.Clear();
                }
                catch (Exception ex) { MessageBox.Show("שגיאה: " + ex.Message); }
            }
            else { MessageBox.Show("נא להזין מחיר תקין"); }
        }

        private void btnShowAll_Click_1(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = bl.Product.GetListedProducts().ToList();
            }
            catch (Exception ex) { MessageBox.Show("שגיאה: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                try
                {
                    bl.Product.DeleteProduct(id);
                    MessageBox.Show("המוצר נמחק בהצלחה");
                    txtId.Clear();
                    btnShowAll_Click_1(sender, e);
                }
                catch (Exception ex) { MessageBox.Show("שגיאה: " + ex.Message); }
            }
            else { MessageBox.Show("נא להזין ID תקין"); }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id) && double.TryParse(txtPrice.Text, out double price))
            {
                try
                {
                    BO.Product p = new BO.Product
                    {
                        ID = id,
                        Name = txtName.Text,
                        Price = price
                    };
                    bl.Product.UpdateProduct(p);
                    MessageBox.Show("המוצר עודכן בהצלחה");
                }
                catch (Exception ex) { MessageBox.Show("שגיאה: " + ex.Message); }
            }
            else { MessageBox.Show("נא להזין ID ומחיר תקינים"); }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}