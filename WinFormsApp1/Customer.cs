using BlApi;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class Customer : Form
    {
        IBl bl = BlApi.Factory.Get();

        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
        }
        
        // הוסף לקוח
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var customer = new BO.Customer
                {
                    ID = int.Parse(textBox2.Text),
                    Name = textBox3.Text,
                    Address = textBox4.Text,
                    Email = textBox5.Text
                };
                bl.Customer.AddCustomer(customer);
                MessageBox.Show("הלקוח נוסף בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        // מחק לקוח
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBox2.Text);
                bl.Customer.DeleteCustomer(id);
                MessageBox.Show("הלקוח נמחק בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        // עדכן לקוח
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                var customer = new BO.Customer
                {
                    ID = int.Parse(textBox2.Text),
                    Name = textBox3.Text,
                    Address = textBox4.Text,
                    Email = textBox5.Text
                };
                bl.Customer.UpdateCustomer(customer);
                MessageBox.Show("הלקוח עודכן בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        // הצג בודד
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(textBox2.Text);
                var customer = bl.Customer.GetCustomer(id);
                textBox3.Text = customer.Name;
                textBox4.Text = customer.Address;
                textBox5.Text = customer.Email;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        // הצג הכל
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = bl.Customer.GetAllCustomers().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }
    }
}