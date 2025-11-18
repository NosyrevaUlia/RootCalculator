using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace RootCalculator
{
    public partial class MainForm : Form
    {
        private Bitmap graphBitmap;

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dataGridViewResults.Columns.Clear();

            dataGridViewResults.Columns.Add("Method", "Метод");
            dataGridViewResults.Columns.Add("Root", "Корень");
            dataGridViewResults.Columns.Add("Iterations", "Итерации");
            dataGridViewResults.Columns.Add("Residual", "Невязка");
            dataGridViewResults.Columns.Add("Error", "Погрешность");

            foreach (DataGridViewColumn column in dataGridViewResults.Columns)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        // Функция: (x - 1)² - 2·cos(x) = 0
        private double Function(double x)
        {
            return Math.Pow(x - 1, 2) - 2 * Math.Cos(x);
        }

        // Производная функции
        private double Derivative(double x)
        {
            return 2 * (x - 1) + 2 * Math.Sin(x);
        }

        // Вторая производная функции
        private double SecondDerivative(double x)
        {
            return 2 + 2 * Math.Cos(x);
        }

        // Интервалы изоляции корней
        private List<(double a, double b)> FindRootIntervals(double start, double end, int segments = 1000)
        {
            List<(double a, double b)> intervals = new List<(double a, double b)>();
            double step = (end - start) / segments;
            double x1 = start;
            double f1 = Function(x1);

            for (int i = 1; i <= segments; i++)
            {
                double x2 = start + i * step;
                double f2 = Function(x2);

                // Если знак функции меняется, значит есть корень
                if (f1 * f2 <= 0)
                {
                    intervals.Add((x1, x2));
                }

                x1 = x2;
                f1 = f2;
            }

            return intervals;
        }

        // Метод деления отрезка пополам (дихотомии)
        private (double root, int iterations, double residual) BisectionMethod(double a, double b, double epsilon)
        {
            if (Function(a) * Function(b) > 0)
                return (double.NaN, 0, double.NaN);

            int iterations = 0;
            double c = a;

            while ((b - a) >= epsilon && iterations < 1000)
            {
                iterations++;
                c = (a + b) / 2;

                if (Math.Abs(Function(c)) < epsilon)
                    break;

                if (Function(c) * Function(a) < 0)
                    b = c;
                else
                    a = c;
            }

            return (c, iterations, Function(c));
        }

        // Метод хорд
        private (double root, int iterations, double residual) ChordMethod(double a, double b, double epsilon)
        {
            if (Function(a) * Function(b) > 0)
                return (double.NaN, 0, double.NaN);

            int iterations = 0;
            double x0, x1;

            if (Function(a) * SecondDerivative(a) > 0)
            {
                x0 = b;
                do
                {
                    iterations++;
                    x1 = a - (Function(a) * (x0 - a)) / (Function(x0) - Function(a));
                    if (Math.Abs(Function(x1)) < epsilon || iterations >= 1000) break;
                    x0 = x1;
                } while (Math.Abs(Function(x1)) >= epsilon);
            }
            else
            {
                x0 = a;
                do
                {
                    iterations++;
                    x1 = x0 - (Function(x0) * (b - x0)) / (Function(b) - Function(x0));
                    if (Math.Abs(Function(x1)) < epsilon || iterations >= 1000) break;
                    x0 = x1;
                } while (Math.Abs(Function(x1)) >= epsilon);
            }

            return (x1, iterations, Function(x1));
        }

        // Метод касательных (Ньютона)
        private (double root, int iterations, double residual) NewtonMethod(double a, double b, double epsilon)
        {
            // Выбираем начальное приближение из того конца, где знак функции и второй производной совпадает
            double x0 = (Function(a) * SecondDerivative(a) > 0) ? a : b;

            // Проверяем, что производная не нулевая
            if (Math.Abs(Derivative(x0)) < 1e-15)
            {
                // Пробуем другой конец
                x0 = (x0 == a) ? b : a;
                if (Math.Abs(Derivative(x0)) < 1e-15)
                    return (double.NaN, 0, double.NaN);
            }

            int iterations = 0;
            double x1 = x0; // Инициализируем x1

            do
            {
                iterations++;
                double derivative = Derivative(x0);
                if (Math.Abs(derivative) < 1e-15)
                    break;

                x1 = x0 - Function(x0) / derivative;

                // Проверяем, что не вышли за границы интервала
                if (x1 < a || x1 > b)
                    return (double.NaN, iterations, double.NaN);

                if (Math.Abs(Function(x1)) < epsilon || iterations >= 1000) break;
                x0 = x1;
            } while (Math.Abs(Function(x1)) >= epsilon);

            return (x1, iterations, Function(x1));
        }

        // Поиск корня с помощью численных методов
        private (double root, int iterations, double residual) NumericalRoot(double a, double b, double epsilon)
        {
            if (Function(a) * Function(b) > 0)
                return (double.NaN, 0, double.NaN);

            double x0 = a;
            double x1 = b;
            int iterations = 0;
            double x2;

            do
            {
                iterations++;
                if (Math.Abs(Function(x1) - Function(x0)) < 1e-15)
                    break;

                x2 = x1 - Function(x1) * (x1 - x0) / (Function(x1) - Function(x0));

                // Проверяем, что не вышли за границы
                if (x2 < a || x2 > b)
                    break;

                if (Math.Abs(Function(x2)) < epsilon || iterations >= 1000) break;

                x0 = x1;
                x1 = x2;
            } while (Math.Abs(Function(x1)) >= epsilon);

            return (x1, iterations, Function(x1));
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double epsilon = double.Parse(txtEpsilon.Text);

                if (a >= b)
                {
                    MessageBox.Show("Начало интервала должно быть меньше конца интервала");
                    return;
                }

                dataGridViewResults.Rows.Clear();

                // Находим все интервалы изоляции корней
                var intervals = FindRootIntervals(a, b);

                if (intervals.Count == 0)
                {
                    MessageBox.Show("На заданном интервале корней не найдено");
                    return;
                }

                // Вычисляем корни на каждом интервале разными методами
                var methods = new Dictionary<string, Func<double, double, double, (double root, int iterations, double residual)>>
                {
                    { "Дихотомия", BisectionMethod },
                    { "Метод хорд", ChordMethod },
                    { "Метод Ньютона", NewtonMethod }
                };

                int rootCounter = 0;
                foreach (var interval in intervals)
                {
                    rootCounter++;
                    foreach (var method in methods)
                    {
                        try
                        {
                            var result = method.Value(interval.a, interval.b, epsilon);
                            if (!double.IsNaN(result.root))
                            {
                                dataGridViewResults.Rows.Add(
                                    $"{method.Key} (корень {rootCounter})",
                                    result.root.ToString("F8"),
                                    result.iterations,
                                    result.residual.ToString("E4"),
                                    Math.Abs(result.residual).ToString("E4")
                                );
                            }
                        }
                        catch (Exception ex)
                        {
                            dataGridViewResults.Rows.Add(
                                $"{method.Key} (корень {rootCounter})",
                                "Ошибка",
                                "-",
                                "-",
                                ex.Message
                            );
                        }
                    }

                    // Добавляем пустую строку между разными корнями для наглядности
                    dataGridViewResults.Rows.Add();
                }

                DrawGraph(a, b);
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DrawGraph(double a, double b)
        {
            int width = panelGraph.Width - 20;
            int height = panelGraph.Height - 20;

            graphBitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(graphBitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                double xMin = a - 0.5;
                double xMax = b + 0.5;

                double yMin = double.MaxValue;
                double yMax = double.MinValue;
                int points = 1000;

                for (int i = 0; i <= points; i++)
                {
                    double x = xMin + (xMax - xMin) * i / points;
                    double y = Function(x);
                    yMin = Math.Min(yMin, y);
                    yMax = Math.Max(yMax, y);
                }

                yMin -= 0.1 * Math.Abs(yMax - yMin);
                yMax += 0.1 * Math.Abs(yMax - yMin);

                double ScaleX(double x) => (x - xMin) / (xMax - xMin) * (width - 40) + 20;
                double ScaleY(double y) => height - 20 - (y - yMin) / (yMax - yMin) * (height - 40);

                // Оси
                Pen axisPen = new Pen(Color.Black, 2);
                g.DrawLine(axisPen, 0, (float)ScaleY(0), width, (float)ScaleY(0));
                g.DrawLine(axisPen, (float)ScaleX(0), 0, (float)ScaleX(0), height);

                // Сетка
                Pen gridPen = new Pen(Color.LightGray, 1);
                for (double x = Math.Ceiling(xMin); x <= Math.Floor(xMax); x += 1)
                {
                    if (x != 0)
                    {
                        g.DrawLine(gridPen, (float)ScaleX(x), 0, (float)ScaleX(x), height);
                    }
                }
                for (double y = Math.Ceiling(yMin); y <= Math.Floor(yMax); y += 1)
                {
                    if (y != 0)
                    {
                        g.DrawLine(gridPen, 0, (float)ScaleY(y), width, (float)ScaleY(y));
                    }
                }

                // График функции
                Pen functionPen = new Pen(Color.Gray, 2);
                PointF[] pointsArray = new PointF[points + 1];

                for (int i = 0; i <= points; i++)
                {
                    double x = xMin + (xMax - xMin) * i / points;
                    double y = Function(x);
                    pointsArray[i] = new PointF((float)ScaleX(x), (float)ScaleY(y));
                }
                g.DrawLines(functionPen, pointsArray);

                // Подписи
                Font labelFont = new Font("Arial", 8);
                Brush labelBrush = Brushes.Black;

                for (double x = Math.Ceiling(xMin); x <= Math.Floor(xMax); x += 1)
                {
                    if (Math.Abs(x) > 0.1)
                    {
                        g.DrawString(x.ToString("F1"), labelFont, labelBrush,
                            (float)ScaleX(x) - 10, (float)ScaleY(0) + 5);
                    }
                }

                for (double y = Math.Ceiling(yMin); y <= Math.Floor(yMax); y += 1)
                {
                    if (Math.Abs(y) > 0.1)
                    {
                        g.DrawString(y.ToString("F1"), labelFont, labelBrush,
                            (float)ScaleX(0) + 5, (float)ScaleY(y) - 8);
                    }
                }

                // Заголовок
                Font titleFont = new Font("Arial", 10, FontStyle.Bold);
                g.DrawString("График функции: (x-1)² - 2·cos(x)", titleFont, Brushes.Gray, 10, 10);

                // Корни на графике
                int rootNumber = 1;
                foreach (DataGridViewRow row in dataGridViewResults.Rows)
                {
                    if (row.Cells["Root"].Value != null &&
                        !string.IsNullOrEmpty(row.Cells["Root"].Value.ToString()) &&
                        double.TryParse(row.Cells["Root"].Value.ToString(), out double root) &&
                        !double.IsNaN(root))
                    {
                        Brush pointBrush = Brushes.Red;
                        float pointSize = 6;
                        g.FillEllipse(pointBrush,
                            (float)ScaleX(root) - pointSize / 2,
                            (float)ScaleY(0) - pointSize / 2,
                            pointSize, pointSize);

                        // Подпись корня
                        g.DrawString($"x{rootNumber}", labelFont, Brushes.Red,
                            (float)ScaleX(root) + 5, (float)ScaleY(0) - 15);
                        rootNumber++;
                    }
                }
            }

            using (Graphics panelGraphics = panelGraph.CreateGraphics())
            {
                panelGraphics.DrawImage(graphBitmap, 0, 0);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridViewResults.Rows.Clear();
            txtA.Text = "0";
            txtB.Text = "3";
            txtEpsilon.Text = "0,000001";

            using (Graphics g = panelGraph.CreateGraphics())
            {
                g.Clear(Color.White);
            }
        }

        private void btnFindRoots_Click(object sender, EventArgs e)
        {
            btnCalculate_Click(sender, e);
        }
    }
}