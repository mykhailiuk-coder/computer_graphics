using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Shape3DViewer
{
    public class MainForm : Form
    {
        private Panel panel3D;
        private NumericUpDown numX, numY, numZ;
        private float angleX, angleY, angleZ;

        private Vector3[] vertices;
        private int[][] faces;
        private Color[] faceColors;

        public MainForm()
        {
            Text = "3D Фігура: 6 граней + кут 45°";
            Size = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true; 

            InitShape();
            SetupUI();

            numX.ValueChanged += (s, e) => { angleX = (float)numX.Value; panel3D.Invalidate(); };
            numY.ValueChanged += (s, e) => { angleY = (float)numY.Value; panel3D.Invalidate(); };
            numZ.ValueChanged += (s, e) => { angleZ = (float)numZ.Value; panel3D.Invalidate(); };
            panel3D.Resize += (s, e) => panel3D.Invalidate();

            angleX = 20; angleY = 35; angleZ = 0;
            numX.Value = 20; numY.Value = 35; numZ.Value = 0;
        }

        private void InitShape()
        {
            vertices = new Vector3[]
            {
                new Vector3(-1, -1, -1), 
                new Vector3( 1, -1, -1), 
                new Vector3( 1,  1, -1), 
                new Vector3(-1,  1, -1),
                new Vector3( 1, -1,  1), 
                new Vector3( 3, -1,  1), 
                new Vector3( 3,  1,  1), 
                new Vector3( 1,  1,  1)  
            };

            faces = new int[][]
            {
                new[] { 0, 1, 2, 3 }, 
                new[] { 4, 5, 6, 7 }, 
                new[] { 0, 1, 5, 4 }, 
                new[] { 3, 2, 6, 7 }, 
                new[] { 0, 3, 7, 4 }, 
                new[] { 1, 2, 6, 5 }  
            };

            // Напівпрозорі кольори для візуалізації вкладеності
            faceColors = new Color[]
            {
                Color.FromArgb(255, Color.IndianRed),
                Color.FromArgb(255, Color.DodgerBlue),
                Color.FromArgb(255, Color.SeaGreen),
                Color.FromArgb(255, Color.Orange),
                Color.FromArgb(255, Color.Purple),
                Color.FromArgb(255, Color.Gold)
            };
        }

        private void SetupUI()
        {
            panel3D = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 20, 30) };
            panel3D.Paint += Panel3D_Paint;
            Controls.Add(panel3D);

            var ctrlPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(40, 40, 50) };

            var lblX = CreateLabel("Вісь X:", 10, 15);
            numX = CreateNumeric(-180, 180, 55, 15);
            var lblY = CreateLabel("Вісь Y:", 160, 15);
            numY = CreateNumeric(-180, 180, 205, 15);
            var lblZ = CreateLabel("Вісь Z:", 310, 15);
            numZ = CreateNumeric(-180, 180, 355, 15);

            ctrlPanel.Controls.AddRange(new Control[] { lblX, numX, lblY, numY, lblZ, numZ });
            Controls.Add(ctrlPanel);
        }

        private Label CreateLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), ForeColor = Color.White, AutoSize = true };
        private NumericUpDown CreateNumeric(decimal min, decimal max, int x, int y) => new NumericUpDown { Minimum = min, Maximum = max, Value = 0, Location = new Point(x, y), Width = 65 };

        private void Panel3D_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(panel3D.BackColor);

            // 1. Поворот вершин
            var rotated = vertices.Select(v => Rotate(v, angleX, angleY, angleZ)).ToArray();

            // 2. Проекція та підготовка точок
            const float fov = 450;
            const float cameraDist = 6f;
            var projected = new Point[rotated.Length];

            for (int i = 0; i < rotated.Length; i++)
            {
                float z = rotated[i].Z + cameraDist;
                if (z < 0.1f) z = 0.1f; // Запобігання діленню на нуль
                float scale = fov / z;
                projected[i] = new Point(
                    (int)(rotated[i].X * scale + panel3D.Width / 2),
                    (int)(rotated[i].Y * scale + panel3D.Height / 2)
                );
            }

            // 3. Сортування граней за глибиною (алгоритм художника)
            var faceOrder = Enumerable.Range(0, faces.Length)
                .Select(i => new { Index = i, AvgZ = faces[i].Select(idx => rotated[idx].Z).Average() })
                .OrderByDescending(f => f.AvgZ);

            // 4. Малювання
            foreach (var f in faceOrder)
            {
                var pts = faces[f.Index].Select(idx => projected[idx]).ToArray();
                g.FillPolygon(new SolidBrush(faceColors[f.Index]), pts);
                g.DrawPolygon(Pens.White, pts);
            }

            // Інформація на екрані
            using (var font = new Font("Segoe UI", 9))
            using (var brush = new SolidBrush(Color.LightGray))
            {
                g.DrawString($"Кут: X={angleX:F1}° Y={angleY:F1}° Z={angleZ:F1}°", font, brush, 10, panel3D.Height - 25);
                g.DrawString("Фігура: похилий гексаедр (ребро нахилу 45° до осі Z)", font, brush, 10, panel3D.Height - 45);
            }
        }

        private Vector3 Rotate(Vector3 v, float ax, float ay, float az)
        {
            float rx = ax * (float)Math.PI / 180f;
            float ry = ay * (float)Math.PI / 180f;
            float rz = az * (float)Math.PI / 180f;

            float x = v.X, y = v.Y, z = v.Z;

            // Поворот навколо X
            float y1 = y * (float)Math.Cos(rx) - z * (float)Math.Sin(rx);
            float z1 = y * (float)Math.Sin(rx) + z * (float)Math.Cos(rx);
            // Поворот навколо Y
            float x2 = x * (float)Math.Cos(ry) + z1 * (float)Math.Sin(ry);
            float z2 = -x * (float)Math.Sin(ry) + z1 * (float)Math.Cos(ry);
            // Поворот навколо Z
            float x3 = x2 * (float)Math.Cos(rz) - y1 * (float)Math.Sin(rz);
            float y3 = x2 * (float)Math.Sin(rz) + y1 * (float)Math.Cos(rz);

            return new Vector3(x3, y3, z2);
        }
    }

    public struct Vector3
    {
        public float X, Y, Z;
        public Vector3(float x, float y, float z) { X = x; Y = y; Z = z; }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
