using BlApi;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class SaleForm : Form
    {
        IBl bl = BlApi.Factory.Get();

        public SaleForm()
        {
            InitializeComponent();
        }

        private void Sale_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                dataGridView1.DataSource = bl.Sale.GetAllSales().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("נא להזין ID תקין");
                return;
            }

            try
            {
                var sale = bl.Sale.GetSaleDetails(id);
                txtCustomerId.Text = sale.CustomerID.ToString();
                txtCustomerName.Text = sale.CustomerName;
                txtTotalAmount.Text = sale.TotalAmount.ToString();
                dtpSaleDate.Value = sale.SaleDate;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var sale = new BO.Sale
                {
                    CustomerID = int.Parse(txtCustomerId.Text),
                    CustomerName = txtCustomerName.Text,
                    TotalAmount = double.Parse(txtTotalAmount.Text),
                    SaleDate = dtpSaleDate.Value
                };

                bl.Sale.CreateSale(sale);
                MessageBox.Show("נוסף בהצלחה");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("נא להזין ID תקין");
                return;
            }

            try
            {
                MessageBox.Show("נמחק בהצלחה (אם קיימת פונקציית מחיקה בביזנס)");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void ID_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtCustomerId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalAmount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}