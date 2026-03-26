using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace GeometryApp
{
    public partial class Form1 : Form
    {
        private NumericUpDown numPointsCount;
        private Button btnGenerateFields;
        private Button btnDraw;
        private Panel canvas;
        private FlowLayoutPanel inputPanel;

        private TrackBar trackRotation;
        private NumericUpDown numScale;

        private List<NumericUpDown> xInputs = new List<NumericUpDown>();
        private List<NumericUpDown> yInputs = new List<NumericUpDown>();

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Геометричний Редактор";
            this.Size = new Size(1000, 700);

            Panel controls = new Panel { Dock = DockStyle.Left, Width = 250, BorderStyle = BorderStyle.FixedSingle };

            Label lblCount = new Label { Text = "Кількість точок:", Top = 10, Left = 10, Width = 150 };
            numPointsCount = new NumericUpDown { Top = 30, Left = 10, Minimum = 2, Maximum = 20, Value = 3 };

            btnGenerateFields = new Button { Text = "Оновити список точок", Top = 60, Left = 10, Width = 220 };
            btnGenerateFields.Click += CreateInputFields;

            inputPanel = new FlowLayoutPanel { Top = 90, Left = 5, Width = 230, Height = 250, AutoScroll = true };

            Label lblRotate = new Label { Text = "Обертання (градуси):", Top = 350, Left = 10, Width = 200 };
            trackRotation = new TrackBar { Top = 370, Left = 10, Width = 220, Minimum = 0, Maximum = 360, TickFrequency = 45 };
            trackRotation.ValueChanged += (s, e) => canvas.Invalidate();

            Label lblScale = new Label { Text = "Масштаб (рази):", Top = 420, Left = 10, Width = 200 };
            numScale = new NumericUpDown { Top = 440, Left = 10, Minimum = 0.1M, Maximum = 5, Value = 1, DecimalPlaces = 1, Increment = 0.1M };
            numScale.ValueChanged += (s, e) => canvas.Invalidate();

            btnDraw = new Button { Text = "Перемалювати", Dock = DockStyle.Bottom, Height = 50, BackColor = Color.LightBlue };
            btnDraw.Click += (s, e) => canvas.Invalidate();

            controls.Controls.AddRange(new Control[] { lblCount, numPointsCount, btnGenerateFields, inputPanel, lblRotate, trackRotation, lblScale, numScale, btnDraw });

            canvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            canvas.Paint += Canvas_Paint;

            this.Controls.Add(canvas);
            this.Controls.Add(controls);
        }

        private void CreateInputFields(object sender, EventArgs e)
        {
            inputPanel.Controls.Clear();
            xInputs.Clear();
            yInputs.Clear();

            int count = (int)numPointsCount.Value;
            for (int i = 0; i < count; i++)
            {
                Label lbl = new Label { Text = $"T{i + 1} (X, Y):", Width = 60 };
                NumericUpDown nX = new NumericUpDown { Width = 60, Maximum = 1000, Value = 100 + (i * 50) };
                NumericUpDown nY = new NumericUpDown { Width = 60, Maximum = 1000, Value = 100 + (i % 2 == 0 ? 0 : 50) };

                inputPanel.Controls.Add(lbl);
                inputPanel.Controls.Add(nX);
                inputPanel.Controls.Add(nY);

                xInputs.Add(nX);
                yInputs.Add(nY);
            }
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            if (xInputs.Count < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            PointF[] points = xInputs.Select((t, i) => new PointF((float)xInputs[i].Value, (float)yInputs[i].Value)).ToArray();

            float centerX = points.Average(p => p.X);
            float centerY = points.Average(p => p.Y);

            Matrix matrix = new Matrix();

            matrix.Translate(centerX, centerY);
            matrix.Rotate(trackRotation.Value);
            matrix.Scale((float)numScale.Value, (float)numScale.Value);
            matrix.Translate(-centerX, -centerY);

            matrix.TransformPoints(points);

            Pen pen = new Pen(Color.Blue, 2);
            if (points.Length > 1)
            {
                g.DrawPolygon(pen, points);
            }

            foreach (var p in points)
            {
                g.FillEllipse(Brushes.Red, p.X - 4, p.Y - 4, 8, 8);
            }

            g.FillEllipse(Brushes.Green, centerX - 3, centerY - 3, 6, 6);
        }
    }
}
