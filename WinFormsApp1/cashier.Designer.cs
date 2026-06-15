using System.Drawing;
namespace UI
{
    partial class cashier
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtProductId = new TextBox();
            txtAmount = new TextBox();
            lblProductId = new Label();
            lblAmount = new Label();
            lblTotal = new Label();
            btnAddProduct = new Button();
            btnFinish = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(149, 35);
            txtProductId.Margin = new Padding(4, 4, 4, 4);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(155, 31);
            txtProductId.TabIndex = 6;
            txtProductId.Text = "22";
            txtProductId.TextChanged += txtProductId_TextChanged;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(149, 88);
            txtAmount.Margin = new Padding(4, 4, 4, 4);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(155, 31);
            txtAmount.TabIndex = 5;
            txtAmount.Text = "2";
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(29, 39);
            lblProductId.Margin = new Padding(4, 0, 4, 0);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(81, 25);
            lblProductId.TabIndex = 4;
            lblProductId.Text = "קוד מוצר";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(29, 91);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(52, 25);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "כמות";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(29, 475);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(206, 29);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "סה\"כ לתשלום: 0 ₪";
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(350, 35);
            btnAddProduct.Margin = new Padding(4, 4, 4, 4);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(150, 44);
            btnAddProduct.TabIndex = 2;
            btnAddProduct.Text = "הוסף מוצר";
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnFinish
            // 
            btnFinish.Location = new Point(350, 91);
            btnFinish.Margin = new Padding(4, 4, 4, 4);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(150, 44);
            btnFinish.TabIndex = 1;
            btnFinish.Text = "סיים הזמנה";
            btnFinish.Click += btnFinish_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 165);
            dataGridView1.Margin = new Padding(4, 4, 4, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(925, 288);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // cashier
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(lblTotal);
            Controls.Add(btnFinish);
            Controls.Add(btnAddProduct);
            Controls.Add(lblAmount);
            Controls.Add(lblProductId);
            Controls.Add(txtAmount);
            Controls.Add(txtProductId);
            Controls.Add(dataGridView1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "cashier";
            Text = "קופאי";
            Load += cashier_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtProductId;
        private TextBox txtAmount;
        private Label lblProductId;
        private Label lblAmount;
        private Label lblTotal;
        private Button btnAddProduct;
        private Button btnFinish;
        private DataGridView dataGridView1;
    }
}