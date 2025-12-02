using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace _4
{
    public partial class Form1 : Form
    {
        // Параметры варианта 5
        private double X0 = 0.5;
        private double lambda = 0.05;

        private List<double> uniformNumbers = new List<double>();
        private List<double> exponentialNumbers = new List<double>();
        private List<double> normalNumbers = new List<double>();

        private PictureBox[] pictureBoxes = new PictureBox[9]; // Изменили на 9 элементов
        private Button btnTask1, btnTask2, btnTask3;
        private Label lblStatus;
        private TabControl tabControl;

        public Form1()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Генерация случайных чисел (Вариант 5)";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем кнопки
            btnTask1 = new Button
            {
                Text = "Выполнить задание 1",
                Location = new Point(20, 20),
                Size = new Size(180, 40),
                Font = new Font("Arial", 10)
            };
            btnTask1.Click += BtnTask1_Click;

            btnTask2 = new Button
            {
                Text = "Выполнить задание 2",
                Location = new Point(210, 20),
                Size = new Size(180, 40),
                Font = new Font("Arial", 10)
            };
            btnTask2.Click += BtnTask2_Click;

            btnTask3 = new Button
            {
                Text = "Выполнить задание 3",
                Location = new Point(400, 20),
                Size = new Size(180, 40),
                Font = new Font("Arial", 10)
            };
            btnTask3.Click += BtnTask3_Click;

            // Статусная строка
            lblStatus = new Label
            {
                Text = "Выберите задание для выполнения",
                Location = new Point(600, 30),
                Size = new Size(400, 30),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            // Создаем TabControl для отображения результатов
            tabControl = new TabControl
            {
                Location = new Point(20, 80),
                Size = new Size(1140, 670),
                Font = new Font("Arial", 10)
            };

            // Создаем вкладки для каждого задания
            string[] taskNames = { "Задание 1: Равномерное", "Задание 2: Экспоненциальное", "Задание 3: Нормальное" };

            for (int i = 0; i < 3; i++)
            {
                TabPage tabPage = new TabPage(taskNames[i]);
                tabPage.Font = new Font("Arial", 10);

                // Создаем PictureBox для PDF
                Label lblPDF = new Label
                {
                    Text = "Функция плотности вероятности (PDF)",
                    Location = new Point(10, 10),
                    Size = new Size(400, 20),
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };

                PictureBox picPDF = new PictureBox
                {
                    Location = new Point(10, 35),
                    Size = new Size(550, 250),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Name = $"picPDF_{i}"
                };

                // Создаем PictureBox для CDF
                Label lblCDF = new Label
                {
                    Text = "Функция распределения (CDF)",
                    Location = new Point(570, 10),
                    Size = new Size(400, 20),
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };

                PictureBox picCDF = new PictureBox
                {
                    Location = new Point(570, 35),
                    Size = new Size(550, 250),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Name = $"picCDF_{i}"
                };

                // Создаем PictureBox для статистической оценки
                Label lblStats = new Label
                {
                    Text = "Статистическая оценка плотности (гистограмма)",
                    Location = new Point(10, 300),
                    Size = new Size(400, 20),
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };

                PictureBox picStats = new PictureBox
                {
                    Location = new Point(10, 325),
                    Size = new Size(1110, 250),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Name = $"picStats_{i}"
                };

                tabPage.Controls.Add(lblPDF);
                tabPage.Controls.Add(picPDF);
                tabPage.Controls.Add(lblCDF);
                tabPage.Controls.Add(picCDF);
                tabPage.Controls.Add(lblStats);
                tabPage.Controls.Add(picStats);

                // Сохраняем ссылки на PictureBox
                // Индексация: 0-2 PDF, 3-5 CDF, 6-8 Stats
                pictureBoxes[i] = picPDF;           // PDF для задания i
                pictureBoxes[i + 3] = picCDF;       // CDF для задания i
                pictureBoxes[i + 6] = picStats;     // Stats для задания i

                tabControl.Controls.Add(tabPage);
            }

            // Добавляем элементы на форму
            this.Controls.Add(btnTask1);
            this.Controls.Add(btnTask2);
            this.Controls.Add(btnTask3);
            this.Controls.Add(lblStatus);
            this.Controls.Add(tabControl);
        }

        // ==================== ЗАДАНИЕ 1 ====================
        private void BtnTask1_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Выполняется задание 1...";
                Application.DoEvents();

                // Генерация чисел
                uniformNumbers = GenerateUniformNumbers(1000, X0);

                // Переключаемся на первую вкладку
                tabControl.SelectedIndex = 0;

                // Рисуем теоретическую PDF (индекс 0)
                DrawFunction(pictureBoxes[0], "Равномерное распределение: PDF", Color.Blue,
                    x => (x >= 0 && x <= 1) ? 1.0 : 0.0, -0.5, 1.5, false);

                // Рисуем теоретическую CDF (индекс 3)
                DrawFunction(pictureBoxes[3], "Равномерное распределение: CDF", Color.Red,
                    x => (x < 0) ? 0 : (x > 1) ? 1 : x, -0.5, 1.5, true);

                // Рисуем статистическую оценку (индекс 6)
                DrawHistogram(uniformNumbers, pictureBoxes[6], "Статистическая оценка равномерного распределения",
                    Color.Blue, 0, 1);

                lblStatus.Text = "Задание 1 выполнено! Сгенерировано 1000 чисел.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в задании 1: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Линейный конгруэнтный метод
        private List<double> GenerateUniformNumbers(int count, double seed)
        {
            List<double> numbers = new List<double>();
            double x = seed;
            double a = 1664525; // стандартные параметры LCG
            double c = 1013904223;
            double m = Math.Pow(2, 32);

            for (int i = 0; i < count; i++)
            {
                x = (a * x + c) % m;
                numbers.Add(x / m); // нормализация к [0, 1)
            }

            return numbers;
        }
        // ==================== ЗАДАНИЕ 2 ====================
        private void BtnTask2_Click(object sender, EventArgs e)
        {
            try
            {
                if (uniformNumbers.Count == 0)
                {
                    MessageBox.Show("Сначала выполните Задание 1!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lblStatus.Text = "Выполняется задание 2...";
                Application.DoEvents();

                // Генерация экспоненциальных чисел
                exponentialNumbers = GenerateExponentialNumbers(1000, lambda, uniformNumbers);

                // Переключаемся на вторую вкладку
                tabControl.SelectedIndex = 1;

                double maxVal = exponentialNumbers.Max();
                if (maxVal <= 0) maxVal = 10; // Запасное значение

                // Теоретическая PDF: f(x) = λ * exp(-λ*x) для x >= 0 (индекс 1)
                DrawFunction(pictureBoxes[1], $"Экспоненциальное распределение: PDF (λ={lambda})", Color.Green,
                    x => (x >= 0) ? lambda * Math.Exp(-lambda * x) : 0, -1, Math.Max(maxVal + 1, 10), false);

                // Теоретическая CDF: F(x) = 1 - exp(-λ*x) для x >= 0 (индекс 4)
                DrawFunction(pictureBoxes[4], $"Экспоненциальное распределение: CDF (λ={lambda})", Color.Orange,
                    x => (x >= 0) ? 1 - Math.Exp(-lambda * x) : 0, -1, Math.Max(maxVal + 1, 10), true);

                // Рисуем статистическую оценку (индекс 7)
                DrawHistogram(exponentialNumbers, pictureBoxes[7],
                    $"Статистическая оценка экспоненциального распределения (λ={lambda})",
                    Color.Green, 0, Math.Max(maxVal, 1));

                lblStatus.Text = "Задание 2 выполнено! Сгенерировано 1000 чисел.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в задании 2: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<double> GenerateExponentialNumbers(int count, double lambda, List<double> uniform)
        {
            List<double> expNumbers = new List<double>();

            for (int i = 0; i < count; i++)
            {
                double u = uniform[i];
                if (u <= 0) u = 0.000001;
                if (u >= 1) u = 0.999999;

                double exp = -Math.Log(1 - u) / lambda;
                expNumbers.Add(exp);
            }
            return expNumbers;
        }

        // ==================== ЗАДАНИЕ 3 ====================
        private void BtnTask3_Click(object sender, EventArgs e)
        {
            try
            {
                if (uniformNumbers.Count == 0)
                {
                    MessageBox.Show("Сначала выполните Задание 1!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lblStatus.Text = "Выполняется задание 3...";
                Application.DoEvents();

                // Генерация нормальных чисел по заданной формуле
                normalNumbers = GenerateNormalNumbers(1000, uniformNumbers);

                // Переключаемся на третью вкладку
                tabControl.SelectedIndex = 2;

                if (normalNumbers.Count == 0)
                {
                    MessageBox.Show("Не удалось сгенерировать нормальные числа", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double minVal = normalNumbers.Min();
                double maxVal = normalNumbers.Max();

                // Если все значения одинаковые, добавляем диапазон
                if (Math.Abs(maxVal - minVal) < 0.001)
                {
                    minVal -= 2;
                    maxVal += 2;
                }

                // Теоретическая PDF нормального распределения (индекс 2)
                DrawFunction(pictureBoxes[2], "Нормальное распределение: PDF", Color.Purple,
                    x => (1.0 / Math.Sqrt(2 * Math.PI)) * Math.Exp(-x * x / 2),
                    Math.Min(minVal - 1, -4), Math.Max(maxVal + 1, 4), false);

                // Теоретическая CDF нормального распределения (упрощенная) (индекс 5)
                DrawFunction(pictureBoxes[5], "Нормальное распределение: CDF", Color.DarkRed,
                    x => 0.5 * (1 + Erf(x / Math.Sqrt(2))),
                    Math.Min(minVal - 1, -4), Math.Max(maxVal + 1, 4), true);

                // Рисуем статистическую оценку (индекс 8)
                DrawHistogram(normalNumbers, pictureBoxes[8],
                    "Статистическая оценка нормального распределения",
                    Color.Purple, minVal, maxVal);

                lblStatus.Text = "Задание 3 выполнено! Сгенерировано 1000 чисел.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в задании 3: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Функция ошибок для CDF нормального распределения
        private double Erf(double x)
        {
            // Аппроксимация функции ошибок
            double a1 = 0.254829592;
            double a2 = -0.284496736;
            double a3 = 1.421413741;
            double a4 = -1.453152027;
            double a5 = 1.061405429;
            double p = 0.3275911;

            int sign = (x < 0) ? -1 : 1;
            x = Math.Abs(x);

            double t = 1.0 / (1.0 + p * x);
            double y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-x * x);

            return sign * y;
        }

        private List<double> GenerateNormalNumbers(int count, List<double> uniform)
        {
            List<double> normal = new List<double>();

            for (int i = 0; i < count; i++)
            {
                double eta = uniform[i];

                // Защита от крайних значений
                if (eta <= 0) eta = 0.000001;
                if (eta >= 1) eta = 0.999999;

                // Формула из задания
                double term = Math.Log(4 * eta * (1 - eta));

                // Проверка на корректность логарифма
                if (term >= 0)
                {
                    // Если term положительный, используем альтернативный метод
                    // Используем метод Бокса-Мюллера как запасной вариант
                    double u1 = eta;
                    double u2 = uniform[(i + 1) % uniform.Count];
                    double z0 = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
                    normal.Add(z0);
                    continue;
                }

                double x = Math.Sign(2 * eta - 1) * Math.Sqrt(-2 * term);
                normal.Add(x);
            }

            return normal;
        }

        // ==================== МЕТОДЫ ДЛЯ РИСОВАНИЯ ====================

        // Метод для рисования функции (PDF или CDF)
        private void DrawFunction(PictureBox pictureBox, string title, Color color,
            Func<double, double> function, double xMin, double xMax, bool isCDF)
        {
            if (pictureBox == null)
            {
                MessageBox.Show($"PictureBox is null for {title}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bitmap bmp = new Bitmap(pictureBox.Width, pictureBox.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int padding = 50;
                int graphWidth = bmp.Width - 2 * padding;
                int graphHeight = bmp.Height - 2 * padding;

                // Находим максимум функции для масштабирования
                double yMax = 0;
                int pointsCount = 200;
                for (int i = 0; i <= pointsCount; i++)
                {
                    double x = xMin + (xMax - xMin) * i / pointsCount;
                    double y = function(x);
                    if (y > yMax) yMax = y;
                }

                if (yMax == 0) yMax = 1; // Защита от деления на ноль

                // Рисуем оси
                using (Pen axisPen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(axisPen, padding, bmp.Height - padding, bmp.Width - padding, bmp.Height - padding);
                    g.DrawLine(axisPen, padding, padding, padding, bmp.Height - padding);
                }

                // Рисуем функцию
                using (Pen funcPen = new Pen(color, 2))
                {
                    List<PointF> points = new List<PointF>();

                    for (int i = 0; i <= pointsCount; i++)
                    {
                        double x = xMin + (xMax - xMin) * i / pointsCount;
                        double y = function(x);

                        // Масштабируем координаты
                        float screenX = padding + (float)((x - xMin) / (xMax - xMin) * graphWidth);
                        float screenY = bmp.Height - padding - (float)(y / yMax * graphHeight);

                        points.Add(new PointF(screenX, screenY));
                    }

                    if (points.Count > 1)
                    {
                        g.DrawLines(funcPen, points.ToArray());
                    }
                }

                // Подписи
                using (Font labelFont = new Font("Arial", 10))
                using (Font titleFont = new Font("Arial", 12, FontStyle.Bold))
                {
                    // Заголовок
                    SizeF titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, Brushes.Black,
                        bmp.Width / 2 - titleSize.Width / 2, 10);

                    // Подписи осей
                    g.DrawString("x", labelFont, Brushes.Black, bmp.Width - 30, bmp.Height - padding + 5);
                    g.DrawString(isCDF ? "F(x)" : "f(x)", labelFont, Brushes.Black,
                        padding - 40, padding);

                    // Подписи значений на оси X
                    for (int i = 0; i <= 5; i++)
                    {
                        float x = padding + i * graphWidth / 5;
                        float y = bmp.Height - padding + 5;

                        double xValue = xMin + (xMax - xMin) * i / 5;
                        string xLabel = xValue.ToString("F2");

                        SizeF textSize = g.MeasureString(xLabel, labelFont);
                        g.DrawString(xLabel, labelFont, Brushes.Black, x - textSize.Width / 2, y);
                    }

                    // Подписи значений на оси Y
                    for (int i = 0; i <= 5; i++)
                    {
                        float x = padding - 35;
                        float y = bmp.Height - padding - i * graphHeight / 5;

                        double yValue = yMax * i / 5;
                        string yLabel = yValue.ToString("F2");

                        SizeF textSize = g.MeasureString(yLabel, labelFont);
                        g.DrawString(yLabel, labelFont, Brushes.Black, x - textSize.Width, y - textSize.Height / 2);
                    }
                }
            }

            pictureBox.Image = bmp;
        }

        // Метод для рисования гистограммы (статистической оценки)
        private void DrawHistogram(List<double> data, PictureBox pictureBox,
            string title, Color color, double minVal, double maxVal)
        {
            if (data.Count == 0 || pictureBox == null) return;

            Bitmap bmp = new Bitmap(pictureBox.Width, pictureBox.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int padding = 60;
                int graphWidth = bmp.Width - 2 * padding;
                int graphHeight = bmp.Height - 2 * padding;

                // Создаем гистограмму
                int bins = 20;
                double[] frequencies = new double[bins];

                // Корректируем диапазон если minVal == maxVal
                if (Math.Abs(maxVal - minVal) < 0.001)
                {
                    minVal -= 1;
                    maxVal += 1;
                }

                double binWidth = (maxVal - minVal) / bins;

                foreach (double val in data)
                {
                    int binIndex = (int)((val - minVal) / binWidth);
                    if (binIndex < 0) binIndex = 0;
                    if (binIndex >= bins) binIndex = bins - 1;
                    frequencies[binIndex]++;
                }

                // Нормализуем
                double maxFreq = frequencies.Max();
                if (maxFreq == 0) maxFreq = 1;

                // Рисуем столбцы гистограммы
                int columnWidth = graphWidth / bins;

                for (int i = 0; i < bins; i++)
                {
                    int columnHeight = (int)(frequencies[i] / maxFreq * graphHeight);
                    int x = padding + i * columnWidth;
                    int y = bmp.Height - padding - columnHeight;

                    using (Brush brush = new SolidBrush(Color.FromArgb(128, color)))
                    {
                        g.FillRectangle(brush, x, y, columnWidth - 2, columnHeight);
                    }
                    g.DrawRectangle(Pens.Black, x, y, columnWidth - 2, columnHeight);
                }

                // Рисуем оси
                using (Pen axisPen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(axisPen, padding, padding, padding, bmp.Height - padding);
                    g.DrawLine(axisPen, padding, bmp.Height - padding, bmp.Width - padding, bmp.Height - padding);
                }

                // Подписи
                using (Font labelFont = new Font("Arial", 10))
                using (Font titleFont = new Font("Arial", 12, FontStyle.Bold))
                {
                    // Заголовок
                    SizeF titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, Brushes.Black,
                        bmp.Width / 2 - titleSize.Width / 2, 10);

                    // Подписи осей
                    g.DrawString("Значение", labelFont, Brushes.Black,
                        bmp.Width / 2 - 30, bmp.Height - padding + 25);
                    g.DrawString("Плотность", labelFont, Brushes.Black,
                        15, padding + graphHeight / 2);

                    // Подписи значений на оси X
                    for (int i = 0; i <= 4; i++)
                    {
                        float x = padding + i * graphWidth / 4;
                        float y = bmp.Height - padding + 5;

                        double xValue = minVal + (maxVal - minVal) * i / 4;
                        string xLabel = xValue.ToString("F2");

                        SizeF textSize = g.MeasureString(xLabel, labelFont);
                        g.DrawString(xLabel, labelFont, Brushes.Black, x - textSize.Width / 2, y);
                    }
                }
            }

            pictureBox.Image = bmp;
        }
    }
}