namespace UI
{
    partial class SaleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtTotalAmount = new TextBox();
            dtpSaleDate = new DateTimePicker();
            dataGridView1 = new DataGridView();
            btnShow = new Button();
            btnShowAll = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ID = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(26, 22);
            txtId.Margin = new Padding(3, 2, 3, 2);
            txtId.Name = "txtId";
            txtId.Size = new Size(132, 23);
            txtId.TabIndex = 0;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(26, 52);
            txtCustomerId.Margin = new Padding(3, 2, 3, 2);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(132, 23);
            txtCustomerId.TabIndex = 1;
            txtCustomerId.TextChanged += txtCustomerId_TextChanged;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(26, 82);
            txtCustomerName.Margin = new Padding(3, 2, 3, 2);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(132, 23);
            txtCustomerName.TabIndex = 2;
            txtCustomerName.TextChanged += txtCustomerName_TextChanged;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(26, 112);
            txtTotalAmount.Margin = new Padding(3, 2, 3, 2);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(132, 23);
            txtTotalAmount.TabIndex = 3;
            txtTotalAmount.TextChanged += txtTotalAmount_TextChanged;
            // 
            // dtpSaleDate
            // 
            dtpSaleDate.Location = new Point(26, 142);
            dtpSaleDate.Margin = new Padding(3, 2, 3, 2);
            dtpSaleDate.Name = "dtpSaleDate";
            dtpSaleDate.Size = new Size(176, 23);
            dtpSaleDate.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.Location = new Point(219, 22);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(438, 188);
            dataGridView1.TabIndex = 5;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(26, 180);
            btnShow.Margin = new Padding(3, 2, 3, 2);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(66, 30);
            btnShow.TabIndex = 6;
            btnShow.Text = "הצג";
            btnShow.Click += btnShow_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(96, 180);
            btnShowAll.Margin = new Padding(3, 2, 3, 2);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(66, 26);
            btnShowAll.TabIndex = 7;
            btnShowAll.Text = "הצג הכל";
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(26, 210);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(66, 26);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "הוספה";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(96, 210);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(66, 26);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "מחיקה";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(61, 240);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(66, 29);
            btnBack.TabIndex = 10;
            btnBack.Text = "חזור";
            btnBack.Click += btnBack_Click;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(175, 30);
            ID.Name = "ID";
            ID.Size = new Size(18, 15);
            ID.TabIndex = 11;
            ID.Text = "ID";
            ID.Click += ID_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 90);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 12;
            label1.Text = "NAME";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 115);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 13;
            label2.Text = "AMOUNT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(175, 60);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 14;
            label3.Text = "PRICE";
            // 
            // SaleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ID);
            Controls.Add(txtId);
            Controls.Add(txtCustomerId);
            Controls.Add(txtCustomerName);
            Controls.Add(txtTotalAmount);
            Controls.Add(dtpSaleDate);
            Controls.Add(dataGridView1);
            Controls.Add(btnShow);
            Controls.Add(btnShowAll);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnBack);
            Margin = new Padding(3, 2, 3, 2);
            Name = "SaleForm";
            Text = "Sale Form";
            Load += Sale_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtTotalAmount;
        private DateTimePicker dtpSaleDate;
        private DataGridView dataGridView1;

        private Button btnShow;
        private Button btnShowAll;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnBack;
        private Label ID;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}