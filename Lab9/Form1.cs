namespace Lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            canvas.Paint += canvas_Paint;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            canvas.Refresh();
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = canvas.Width;
            int h = canvas.Height;

            // центр координат
            int cx = w / 2;
            int cy = h / 2;

            // 1. малюємо осі
            Pen axisPen = new Pen(Color.Black, 2);

            g.DrawLine(axisPen, 0, cy, w, cy); // X
            g.DrawLine(axisPen, cx, 0, cx, h); // Y

            for (int i = -15; i <= 15; i++)
            {
                g.DrawString(i.ToString(), this.Font, Brushes.Gray,
                    cx + i * 20, cy);
                g.DrawString(i.ToString(), this.Font, Brushes.Gray,
                    cx, cy - i * 20);
            }

            // 2. читаємо a
            if (!double.TryParse(txtA.Text, out double a))
                return;

            // 3. малюємо графік
            Pen graphPen = new Pen(Color.Red, 2);

            double scale = 20; // масштаб

            Point? prev = null;

            for (double t = 0; t <= 20; t += 0.01)
            {
                double x = a * (t - Math.Sin(t));
                double y = a * (t - Math.Cos(t));

                int px = cx + (int)(x * scale);
                int py = cy - (int)(y * scale);

                Point current = new Point(px, py);

                if (prev != null)
                    g.DrawLine(graphPen, prev.Value, current);

                prev = current;
            }
        }
    }
}
