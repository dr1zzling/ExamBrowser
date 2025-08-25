using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ExamBrowser
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.panel1.Paint += panel1_Paint; // aktifkan custom paint

            // Set hint untuk username dan password
            SetPlaceholder(TBLogin_usn, "Username");
            SetPlaceholder(TBLogin_pw, "Password", isPassword: true);

            // Set focus default ke panel agar textbox tidak auto aktif
            this.Shown += Login_Shown;
        }

        private void Login_Shown(object sender, EventArgs e)
        {
            panel1.Focus(); // panel1 menjadi fokus awal
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 25;
            int borderThickness = 2;
            Color borderColor = Color.Gray;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = panel1.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;

            using (GraphicsPath path = GetRoundedPath(rect, borderRadius))
            using (Pen pen = new Pen(borderColor, borderThickness))
            {
                panel1.Region = new Region(path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r = radius;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();

            return path;
        }

        // Fungsi untuk membuat placeholder/hint
        private void SetPlaceholder(TextBox textBox, string placeholder, bool isPassword = false)
        {
            // tampilkan hint hanya saat textbox kosong
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
                if (isPassword) textBox.UseSystemPasswordChar = false;
            }

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                    if (isPassword) textBox.UseSystemPasswordChar = true;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                    if (isPassword) textBox.UseSystemPasswordChar = false;
                }
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            mapelLogin mapellogin = new mapelLogin();
            this.Hide();
            mapellogin.ShowDialog();
            this.Close();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
