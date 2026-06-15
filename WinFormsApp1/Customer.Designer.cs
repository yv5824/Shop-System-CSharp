namespace UI
{
    partial class Customer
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
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();

            // textBox2 - ID
            textBox2.Location = new Point(119, 28);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);

            // textBox3 - Name
            textBox3.Location = new Point(119, 70);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);

            // textBox4 - Address
            textBox4.Location = new Point(119, 112);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);

            // textBox5 - Phone
            textBox5.Location = new Point(119, 154);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);

            // label1
            label1.Location = new Point(23, 31);
            label1.Text = "ID";
            label1.AutoSize = true;

            // label2
            label2.Location = new Point(23, 73);
            label2.Text = "Name";
            label2.AutoSize = true;

            // label3
            label3.Location = new Point(23, 115);
            label3.Text = "Address";
            label3.AutoSize = true;

            // label4
            label4.Location = new Point(23, 157);
            label4.Text = "Phone";
            label4.AutoSize = true;

            // button1 - הוסף
            button1.Location = new Point(280, 28);
            button1.Size = new Size(100, 35);
            button1.Text = "הוסף";
            button1.Click += button1_Click;

            // button2 - מחק
            button2.Location = new Point(280, 73);
            button2.Size = new Size(100, 35);
            button2.Text = "מחק";
            button2.Click += button2_Click;

            // button3 - עדכן
            button3.Location = new Point(280, 118);
            button3.Size = new Size(100, 35);
            button3.Text = "עדכן";
            button3.Click += button3_Click;

            // button4 - הצג בודד
            button4.Location = new Point(280, 163);
            button4.Size = new Size(100, 35);
            button4.Text = "הצג בודד";
            button4.Click += button4_Click;

            // button5 - הצג הכל
            button5.Location = new Point(280, 208);
            button5.Size = new Size(100, 35);
            button5.Text = "הצג הכל";
            button5.Click += button5_Click;

            // dataGridView1
            dataGridView1.Location = new Point(23, 260);
            dataGridView1.Size = new Size(740, 160);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Name = "Customer";
            Text = "לקוחות";
            Load += Customer_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
    }
}