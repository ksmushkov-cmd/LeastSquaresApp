using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LeastSquaresApp
{
    public partial class Form1 : Form
    {
        // Хранилище точек
        private List<(double X, double Y)> _points = new List<(double, double)>();

        // Коэффициенты для графиков (a0, a1, a2)
        private double[] _coeffsLinear;
        private double[] _coeffsQuadratic;

        public Form1()
        {
            InitializeComponent();
            SetupGrid();
        }


        private void SetupGrid()
        {
            dgvData.Columns.Clear();
            dgvData.Columns.Add("X", "X");
            dgvData.Columns.Add("Y", "Y");
        }

        private void menuRandomData_Click(object sender, EventArgs e)
        {
            var rand = new Random();
            int count = rand.Next(5, 15); // количество точек

            dgvData.Rows.Clear();
            for (int i = 0; i < count; ++i)
            {
                double x = Math.Round(rand.NextDouble() * 10 - 5, 2); // от -5 до 5
                double y = Math.Round(2.5 * x + 1.0 + (rand.NextDouble() * 4 - 2), 2);
                dgvData.Rows.Add(x.ToString(CultureInfo.InvariantCulture), y.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void menuClear_Click(object sender, EventArgs e)
        {
            dgvData.Rows.Clear();
            _points.Clear();
            _coeffsLinear = null;
            _coeffsQuadratic = null;
            rtbResult.Clear();
            pictureBox1.Image = null;
            txtPredictX.Clear();
        }

        private void menuExit_Click(object sender, EventArgs e) => Close();


        private void menuCalculate_Click(object sender, EventArgs e)
        {
            rtbResult.Clear();
            _points.Clear();
            _coeffsLinear = null;
            _coeffsQuadratic = null;

            // 1. Чтение данных из DataGridView с проверкой
            foreach (DataGridViewRow row in dgvData.Rows)
            {
                if (row.IsNewRow) continue;

                string sx = row.Cells[0].Value?.ToString();
                string sy = row.Cells[1].Value?.ToString();

                if (string.IsNullOrWhiteSpace(sx) || string.IsNullOrWhiteSpace(sy))
                    continue;

                if (!TryParseDouble(sx, out double x) || !TryParseDouble(sy, out double y))
                {
                    MessageBox.Show($"Некорректные данные в строке {row.Index + 1}. Введите числа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _points.Add((x, y));
            }

            if (_points.Count < 3)
            {
                MessageBox.Show("Введите хотя бы 3 точки для корректного расчета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Выбор метода и вычисление коэффициентов по аналитическим формулам МНК
            try
            {
                if (rbLinear.Checked)
                {
                    _coeffsLinear = CalculateLinearCoefficients();
                    ShowEquation(_coeffsLinear);
                }
                else
                {
                    _coeffsQuadratic = CalculateQuadraticCoefficients();
                    ShowEquation(_coeffsQuadratic);
                }

                // 3. Отрисовка графика
                DrawPlot();

                // 4. Расчет Xn (предсказание)
                CalculatePrediction();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Аналитические формулы МНК для линейной функции (n=1)
        private double[] CalculateLinearCoefficients()
        {
            int N = _points.Count;
            double sumX = _points.Sum(p => p.X);
            double sumY = _points.Sum(p => p.Y);
            double sumXY = _points.Sum(p => p.X * p.Y);
            double sumX2 = _points.Sum(p => p.X * p.X);

            double denominator = N * sumX2 - sumX * sumX;
            if (Math.Abs(denominator) < 1e-10)
                throw new Exception("Невозможно вычислить коэффициенты: все значения X одинаковы (или почти одинаковы).");

            double a1 = (N * sumXY - sumX * sumY) / denominator;
            double a0 = (sumY - a1 * sumX) / N;

            return new double[] { a0, a1 };
        }

        // Аналитические формулы МНК для квадратичной функции (n=2)
        // (Используем метод Крамера для системы нормальных уравнений 3x3)
        private double[] CalculateQuadraticCoefficients()
        {
            int N = _points.Count;
            double sumX = _points.Sum(p => p.X);
            double sumX2 = _points.Sum(p => p.X * p.X);
            double sumX3 = _points.Sum(p => Math.Pow(p.X, 3));
            double sumX4 = _points.Sum(p => Math.Pow(p.X, 4));

            double sumY = _points.Sum(p => p.Y);
            double sumXY = _points.Sum(p => p.X * p.Y);
            double sumX2Y = _points.Sum(p => p.X * p.X * p.Y);

            // Вычисляем определитель матрицы системы (Δ)
            double det = N * (sumX2 * sumX4 - sumX3 * sumX3)
                       - sumX * (sumX * sumX4 - sumX3 * sumX2)
                       + sumX2 * (sumX * sumX3 - sumX2 * sumX2);

            if (Math.Abs(det) < 1e-10)
                throw new Exception("Матрица вырождена. Проверьте данные (возможно, точки лежат на одной прямой или их слишком мало).");

            // Определитель Δ0
            double det0 = sumY * (sumX2 * sumX4 - sumX3 * sumX3)
                        - sumX * (sumXY * sumX4 - sumX3 * sumX2Y)
                        + sumX2 * (sumXY * sumX3 - sumX2 * sumX2Y);

            // Определитель Δ1
            double det1 = N * (sumXY * sumX4 - sumX3 * sumX2Y)
                        - sumY * (sumX * sumX4 - sumX3 * sumX2)
                        + sumX2 * (sumX * sumX2Y - sumXY * sumX2);

            // Определитель Δ2
            double det2 = N * (sumX2 * sumX2Y - sumXY * sumX3)
                        - sumX * (sumX * sumX2Y - sumXY * sumX2)
                        + sumY * (sumX * sumX3 - sumX2 * sumX2);

            double a0 = det0 / det;
            double a1 = det1 / det;
            double a2 = det2 / det;

            return new double[] { a0, a1, a2 };
        }

        private void ShowEquation(double[] coeffs)
        {
            if (coeffs.Length == 2)
            {
                rtbResult.AppendText($"Уравнение (n=1):\r\ny = {coeffs[0]:F4} + {coeffs[1]:F4} * x\r\n\r\n");
            }
            else
            {
                rtbResult.AppendText($"Уравнение (n=2):\r\ny = {coeffs[0]:F4} + {coeffs[1]:F4} * x + {coeffs[2]:F4} * x^2\r\n\r\n");
            }
        }

        private void CalculatePrediction()
        {
            if (string.IsNullOrWhiteSpace(txtPredictX.Text)) return;

            if (!TryParseDouble(txtPredictX.Text, out double xn))
            {
                MessageBox.Show("Некорректное значение Xn.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double yPred = 0;
            if (rbLinear.Checked && _coeffsLinear != null)
            {
                yPred = _coeffsLinear[0] + _coeffsLinear[1] * xn;
                rtbResult.AppendText($"Предсказание для Xn = {xn}:\r\nY = {yPred:F6}\r\n");
            }
            else if (rbQuadratic.Checked && _coeffsQuadratic != null)
            {
                yPred = _coeffsQuadratic[0] + _coeffsQuadratic[1] * xn + _coeffsQuadratic[2] * xn * xn;
                rtbResult.AppendText($"Предсказание для Xn = {xn}:\r\nY = {yPred:F6}\r\n");
            }
        }

        private void DrawPlot()
        {
            if (_points.Count == 0) return;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;
            var bmp = new Bitmap(w, h);

            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                const int pad = 40;
                int plotW = w - 2 * pad, plotH = h - 2 * pad;

                double minX = _points.Min(p => p.X);
                double maxX = _points.Max(p => p.X);
                double minY = _points.Min(p => p.Y);
                double maxY = _points.Max(p => p.Y);

                double xRange = maxX - minX;
                double yRange = maxY - minY;
                if (xRange == 0) xRange = 1;
                if (yRange == 0) yRange = 1;

                minX -= xRange * 0.1; maxX += xRange * 0.1;
                minY -= yRange * 0.1; maxY += yRange * 0.1;

                Func<double, float> X = x => (float)(pad + (x - minX) / (maxX - minX) * plotW);
                Func<double, float> Y = y => (float)(h - pad - (y - minY) / (maxY - minY) * plotH);

                using (var axis = new Pen(Color.LightGray, 1))
                {
                    float y0 = Y(0);
                    if (y0 >= pad && y0 <= h - pad) g.DrawLine(axis, pad, y0, w - pad, y0);
                    float x0 = X(0);
                    if (x0 >= pad && x0 <= w - pad) g.DrawLine(axis, x0, pad, x0, h - pad);
                }

                DrawApproximationLines(g, X, Y, minX, maxX);

                using (var brush = new SolidBrush(Color.Blue))
                {
                    foreach (var p in _points)
                    {
                        g.FillEllipse(brush, X(p.X) - 4, Y(p.Y) - 4, 8, 8);
                    }
                }

                using (var font = new Font("Segoe UI", 8))
                {
                    g.DrawString($"X от {minX:F2} до {maxX:F2}", font, Brushes.Black, pad, 5);
                    g.DrawString($"Y от {minY:F2} до {maxY:F2}", font, Brushes.Black, pad, 20);
                }
            }
            pictureBox1.Image = bmp;
        }

        private void DrawApproximationLines(Graphics g, Func<double, float> X, Func<double, float> Y, double minX, double maxX)
        {
            int steps = 200;
            double dx = (maxX - minX) / steps;

            if (_coeffsLinear != null)
            {
                using (var pen = new Pen(Color.Red, 2))
                {
                    PointF? prev = null;
                    for (int i = 0; i <= steps; i++)
                    {
                        double x = minX + i * dx;
                        double y = _coeffsLinear[0] + _coeffsLinear[1] * x;
                        var p = new PointF(X(x), Y(y));
                        if (prev.HasValue) g.DrawLine(pen, prev.Value, p);
                        prev = p;
                    }
                }
            }

            if (_coeffsQuadratic != null)
            {
                using (var pen = new Pen(Color.Green, 2))
                {
                    PointF? prev = null;
                    for (int i = 0; i <= steps; i++)
                    {
                        double x = minX + i * dx;
                        double y = _coeffsQuadratic[0] + _coeffsQuadratic[1] * x + _coeffsQuadratic[2] * x * x;
                        var p = new PointF(X(x), Y(y));
                        if (prev.HasValue) g.DrawLine(pen, prev.Value, p);
                        prev = p;
                    }
                }
            }
        }

        private static bool TryParseDouble(string s, out double v)
        {
            s = (s ?? "").Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }
    }
}