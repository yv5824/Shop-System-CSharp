using BlApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Order : Form
    {
        IBl bl = BlApi.Factory.Get();
        public Order()
        {
            InitializeComponent();
        }

        private void Order_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        //private void btnShow_Click(object sender, EventArgs e)
        //{
        //    int id = int.Parse(textBox1.Text);
        //    var Order = bl.Order.GetOrder(id);

        //    MessageBox.Show(Order.ToString()); 
        //}
    }
}
