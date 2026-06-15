using BlApi;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class cashier : Form
    {
        // אתחול שכבת הלוגיקה והזמנה חדשה
        IBl bl = BlApi.Factory.Get();
        BO.Order currentOrder = new BO.Order();

        public cashier()
        {
            InitializeComponent();
        }

        private void cashier_Load(object sender, EventArgs e)
        {
            // אתחול רשימת הפריטים בהזמנה עם טעינת הטופס
            currentOrder.Items = new List<BO.ProductInOrder>();
            UpdateOrderDisplay();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            // בדיקה בטוחה של הקלט למניעת שגיאות פורמט (Format Exception)
            bool isIdValid = int.TryParse(txtProductId.Text, out int id);
            bool isAmountValid = int.TryParse(txtAmount.Text, out int amount);

            if (!isIdValid || !isAmountValid)
            {
                MessageBox.Show("נא להזין מספרים תקינים בשדות המזהה והכמות.", "שגיאת קלט");
                return;
            }

            try
            {
                // ניסיון הוספת המוצר דרך שכבת ה-BL
                bl.Order.AddProductToOrder(currentOrder, id, amount);

                // עדכון התצוגה וניקוי שדות הקלט
                UpdateOrderDisplay();
                txtProductId.Clear();
                txtAmount.Clear();
                txtProductId.Focus();
            }
            catch (Exception ex)
            {
                // טיפול בשגיאות לוגיות  מוצר לא נמצא או חוסר במלאי)
                MessageBox.Show("שגיאה: " + ex.Message, "שגיאת מערכת");
            }
        }
        private void txtProductId_TextChanged(object sender, EventArgs e)
        {
            // אפשר להשאיר ריק או להוסיף לוגיקה
        }
        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (currentOrder.Items == null || currentOrder.Items.Count == 0)
            {
                MessageBox.Show("לא ניתן לבצע הזמנה ריקה.");
                return;
            }

            try
            {
                // סיום ההזמנה ושמירתה במערכת
                bl.Order.DoOrder(currentOrder);
                MessageBox.Show("ההזמנה בוצעה בהצלחה!", "אישור");

                // איפוס המסך להזמנה חדשה
                currentOrder = new BO.Order();
                currentOrder.Items = new List<BO.ProductInOrder>();
                UpdateOrderDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בביצוע ההזמנה: " + ex.Message);
            }
        }

        private void UpdateOrderDisplay()
        {
            // ריענון מקור הנתונים של הטבלה
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = currentOrder.Items;

            // עדכון תווית המחיר הסופי
            lblTotal.Text = $"סה\"כ לתשלום: {currentOrder.endPrice} ₪";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}