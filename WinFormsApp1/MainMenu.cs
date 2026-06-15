using System;
using System.Windows.Forms;

namespace UI
{
    public class MainMenu : Form
    {
        public MainMenu()
        {
            Text = "מערכת קופה רושמת";
            ClientSize = new System.Drawing.Size(350, 320);
            RightToLeft = RightToLeft.Yes;

            var lbl = new Label
            {
                Text = "ברוכים הבאים למערכת הקופה",
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(30, 20),
                AutoSize = true
            };
            Controls.Add(lbl);

            AddButton("ניהול מוצרים (מנהל)", 80, (s, e) => new manager().Show());
            AddButton("ניהול לקוחות", 130, (s, e) => new Customer().Show());
            AddButton("ניהול מבצעים", 180, (s, e) => new SaleForm().Show());
            AddButton("קופאי - הזמנה חדשה", 230, (s, e) => new cashier().Show());
        }

        void AddButton(string text, int y, EventHandler handler)
        {
            var btn = new Button
            {
                Text = text,
                Location = new System.Drawing.Point(75, y),
                Size = new System.Drawing.Size(200, 40)
            };
            btn.Click += handler;
            Controls.Add(btn);
        }
    }
}