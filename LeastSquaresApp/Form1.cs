using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using ExcelDataReader; 

namespace LeastSquaresApp
{
    public partial class Form1 : Form
    {
        private List<(double X, double Y)> _points = new List<(double, double)>();
        private double[] _coeffsLinear;
        private double[] _coeffsQuadratic;

        public Form1()
        {
            InitializeComponent();
            SetupGrid();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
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
            int count = rand.Next(5, 15);

            dgvData.Rows.Clear();
            for (int i = 0; i < count; i++)
            {
                double x = Math.Round(rand.NextDouble() * 10 - 5, 2);
                double y = Math.Round(2.5 * x + 1.0 + (rand.NextDouble() * 4 - 2), 2);
                dgvData.Rows.Add(x.ToString(CultureInfo.InvariantCulture), y.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void menuLoadExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadFromExcel(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при чтении Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadFromExcel(string filePath)
        {
            dgvData.Rows.Clear();
            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = false }
                    });

                    var table = result.Tables[0]; // Берем первый лист

                    // Проверяем, есть ли данные
                    if (table.Rows.Count == 0)
                        throw new Exception("Файл пуст.");

                    // Пытаемся понять, есть ли заголовки (если в первой строке не числа)
                    int startRow = 0;
                    if (!double.TryParse(table.Rows[0][0]?.ToString(), out _))
                    {
                        startRow = 1; // Пропускаем первую строку, если там текст (X, Y)
                    }

                    for (int i = startRow; i < table.Rows.Count; i++)
                    {
                        string sx = table.Rows[i][0]?.ToString();
                        string sy = table.Rows[i][1]?.ToString();

                        if (!string.IsNullOrWhiteSpace(sx) && !string.IsNullOrWhiteSpace(sy))
                        {
                            dgvData.Rows.Add(sx, sy);
                        }
                    }
                }
            }
        }

        private async void menuLoadGoogle_Click(object sender, EventArgs e)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 500;
                prompt.Height = 150;
                prompt.Text = "Загрузка из Google Table";
                prompt.StartPosition = FormStartPosition.CenterParent;

                Label lbl = new Label() { Left = 10, Top = 20, Text = "Вставьте ссылку на CSV-экспорт Google Таблицы:", Width = 460 };
                TextBox txtUrl = new TextBox() { Left = 10, Top = 45, Width = 460 };
                Button btnOk = new Button() { Text = "Загрузить", Left = 350, Width = 120, Top = 75, DialogResult = DialogResult.OK };

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txtUrl);
                prompt.Controls.Add(btnOk);
                prompt.AcceptButton = btnOk;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    string url = txtUrl.Text.Trim();
                    if (string.IsNullOrEmpty(url)) return;

                    // Логика: если вставили обычную ссылку, пытаемся преобразовать её в CSV-экспорт
                    if (url.Contains("/edit"))
                    {
                        url = url.Replace("/edit#gid=", "/export?format=csv&gid=");
                        url = url.Replace("/edit", "/export?format=csv");
                    }

                    try
                    {
                        using (HttpClient client = new HttpClient())
                        {
                            string csvData = await client.GetStringAsync(url);
                            LoadFromCsv(csvData);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки из Google: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadFromCsv(string csvContent)
        {
            dgvData.Rows.Clear();
            string[] lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int startRow = 0;
            // Проверка на заголовки
            string[] firstLine = lines[0].Split(new[] { ',', ';' });
            if (firstLine.Length > 0 && !double.TryParse(firstLine[0], NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                startRow = 1;
            }

            for (int i = startRow; i < lines.Length; i++)
            {
                // Разделитель может быть запятая или точка с запятой (зависит от локали)
                string[] parts = lines[i].Split(new[] { ',', ';' });
                if (parts.Length >= 2)
                {
                    dgvData.Rows.Add(parts[0].Trim(), parts[1].Trim());
                }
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

                DrawPlot();
                CalculatePrediction();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double[] CalculateLinearCoefficients()
        {
            int N = _points.Count;
            double sumX = _points.Sum(p => p.X);
            double sumY = _points.Sum(p => p.Y);
            double sumXY = _points.Sum(p => p.X * p.Y);
            double sumX2 = _points.Sum(p => p.X * p.X);

            double denominator = N * sumX2 - sumX * sumX;
            if (Math.Abs(denominator) < 1e-10)
                throw new Exception("Невозможно вычислить коэффициенты: все значения X одинаковы.");

            double a1 = (N * sumXY - sumX * sumY) / denominator;
            double a0 = (sumY - a1 * sumX) / N;

            return new double[] { a0, a1 };
        }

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

            double det = N * (sumX2 * sumX4 - sumX3 * sumX3)
                       - sumX * (sumX * sumX4 - sumX3 * sumX2)
                       + sumX2 * (sumX * sumX3 - sumX2 * sumX2);

            if (Math.Abs(det) < 1e-10)
                throw new Exception("Матрица вырождена. Проверьте данные.");

            double det0 = sumY * (sumX2 * sumX4 - sumX3 * sumX3)
                        - sumX * (sumXY * sumX4 - sumX3 * sumX2Y)
                        + sumX2 * (sumXY * sumX3 - sumX2 * sumX2Y);

            double det1 = N * (sumXY * sumX4 - sumX3 * sumX2Y)
                        - sumY * (sumX * sumX4 - sumX3 * sumX2)
                        + sumX2 * (sumX * sumX2Y - sumXY * sumX2);

            double det2 = N * (sumX2 * sumX2Y - sumXY * sumX3)
                        - sumX * (sumX * sumX2Y - sumXY * sumX2)
                        + sumY * (sumX * sumX3 - sumX2 * sumX2);

            return new double[] { det0 / det, det1 / det, det2 / det };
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

                const int pad = 50;
                int plotW = w - 2 * pad, plotH = h - 2 * pad;

                double minX = _points.Min(p => p.X);
                double maxX = _points.Max(p => p.X);
                double minY = _points.Min(p => p.Y);
                double maxY = _points.Max(p => p.Y);

                if (_coeffsLinear != null)
                {
                    double y1 = _coeffsLinear[0] + _coeffsLinear[1] * minX;
                    double y2 = _coeffsLinear[0] + _coeffsLinear[1] * maxX;
                    minY = Math.Min(minY, Math.Min(y1, y2));
                    maxY = Math.Max(maxY, Math.Max(y1, y2));
                }
                if (_coeffsQuadratic != null)
                {
                    double y1 = _coeffsQuadratic[0] + _coeffsQuadratic[1] * minX + _coeffsQuadratic[2] * minX * minX;
                    double y2 = _coeffsQuadratic[0] + _coeffsQuadratic[1] * maxX + _coeffsQuadratic[2] * maxX * maxX;
                    minY = Math.Min(minY, Math.Min(y1, y2));
                    maxY = Math.Max(maxY, Math.Max(y1, y2));
                }

                double xRange = maxX - minX;
                double yRange = maxY - minY;
                if (xRange == 0) xRange = 1;
                if (yRange == 0) yRange = 1;

                minX -= xRange * 0.1; maxX += xRange * 0.1;
                minY -= yRange * 0.1; maxY += yRange * 0.1;

                Func<double, float> X = x => (float)(pad + (x - minX) / (maxX - minX) * plotW);
                Func<double, float> Y = y => (float)(h - pad - (y - minY) / (maxY - minY) * plotH);

                DrawGridAndAxes(g, X, Y, minX, maxX, minY, maxY, pad, w, h);
                DrawApproximationLines(g, X, Y, minX, maxX);

                using (var brush = new SolidBrush(Color.Blue))
                {
                    foreach (var p in _points)
                    {
                        g.FillEllipse(brush, X(p.X) - 4, Y(p.Y) - 4, 8, 8);
                    }
                }
            }
            pictureBox1.Image = bmp;
        }

        private void DrawGridAndAxes(Graphics g, Func<double, float> X, Func<double, float> Y,
            double minX, double maxX, double minY, double maxY, int pad, int w, int h)
        {
            using (var gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            using (var axisPen = new Pen(Color.Gray, 2))
            using (var font = new Font("Segoe UI", 8))
            using (var textBrush = new SolidBrush(Color.Black))
            {
                double stepX = FindNiceStep(maxX - minX, 10);
                double stepY = FindNiceStep(maxY - minY, 10);

                for (double x = Math.Ceiling(minX / stepX) * stepX; x <= maxX; x += stepX)
                {
                    float px = X(x);
                    g.DrawLine(gridPen, px, pad, px, h - pad);
                    string label = x.ToString("0.##");
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, px - size.Width / 2, h - pad + 5);
                }

                for (double y = Math.Ceiling(minY / stepY) * stepY; y <= maxY; y += stepY)
                {
                    float py = Y(y);
                    g.DrawLine(gridPen, pad, py, w - pad, py);
                    string label = y.ToString("0.##");
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, pad - size.Width - 5, py - size.Height / 2);
                }

                float y0 = Y(0);
                if (y0 >= pad && y0 <= h - pad) g.DrawLine(axisPen, pad, y0, w - pad, y0);

                float x0 = X(0);
                if (x0 >= pad && x0 <= w - pad) g.DrawLine(axisPen, x0, pad, x0, h - pad);
            }
        }

        private double FindNiceStep(double range, int targetSteps)
        {
            double rawStep = range / targetSteps;
            double mag = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
            double norm = rawStep / mag;
            double niceNorm = 1;
            if (norm > 5) niceNorm = 10;
            else if (norm > 2) niceNorm = 5;
            else if (norm > 1) niceNorm = 2;

            return niceNorm * mag;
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