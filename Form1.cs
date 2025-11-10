using System;
using System.Windows.Forms;

namespace dod5_1_2_3_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Встановлення значень за замовчуванням
            radioMDN.Checked = true;
            radioNone.Checked = true; // За замовчуванням не вибрано жодної функції

            textBoxA.Text = "1";
            textBoxB.Text = "2";
            textBoxEPS.Text = "0.0001";
            textBoxKmax.Text = "100";

            // Спочатку приховуємо Kmax (бо обрано МДН)
            label8.Visible = false;
            textBoxKmax.Visible = false;
        }

        private void radioMDN_CheckedChanged(object sender, EventArgs e)
        {
            // При виборі МДН приховуємо Kmax
            if (radioMDN.Checked)
            {
                label8.Visible = false;
                textBoxKmax.Visible = false;
            }
        }

        private void RadioNewton_CheckedChanged(object sender, EventArgs e)
        {
            // При виборі Ньютона показуємо Kmax
            if (RadioNewton.Checked)
            {
                label8.Visible = true;
                textBoxKmax.Visible = true;
            }
        }

        private double Function(double x)
        {
            // Перевіряємо, яку функцію обрано
            if (radioButton1.Checked)
                return x * x * x - x - 2;
            else if (radioButton2.Checked)
                return Math.Cos(x) - x;
            else if (radioEq3.Checked)
                return Math.Exp(x) - 3 * x;
            else
            {
                // Якщо не вибрано жодної функції
                throw new ArgumentException("Не вибрано жодну функцію. Будь ласка, виберіть рівняння для розв'язання.");
            }
        }

        private double Derivative(double x)
        {
            if (radioButton1.Checked)
                return 3 * x * x - 1;
            else if (radioButton2.Checked)
                return -Math.Sin(x) - 1;
            else if (radioEq3.Checked)
                return Math.Exp(x) - 3;
            else
            {
                throw new ArgumentException("Не вибрано жодну функцію");
            }
        }

        private void BisectionMethod(double a, double b, double epsilon, int kmax, out double root, out int iterations)
        {
            double fa = Function(a);
            double fb = Function(b);

            if (fa * fb >= 0)
                throw new ArgumentException("Функція не змінює знак на кінцях інтервалу");

            iterations = 0;
            root = a;

            while ((b - a) >= epsilon && iterations < kmax)
            {
                root = (a + b) / 2;
                double fc = Function(root);

                if (Math.Abs(fc) < epsilon)
                    break;

                if (fa * fc < 0)
                    b = root;
                else
                {
                    a = root;
                    fa = fc;
                }

                iterations++;
            }
        }

        private void NewtonMethod(double x0, double epsilon, int kmax, out double root, out int iterations)
        {
            root = x0;
            iterations = 0;

            while (iterations < kmax)
            {
                double fx = Function(root);
                double dfx = Derivative(root);

                if (Math.Abs(dfx) < 1e-15)
                    throw new ArgumentException("Похідна дуже мала");

                double xNew = root - fx / dfx;

                if (Math.Abs(xNew - root) < epsilon && Math.Abs(fx) < epsilon)
                    break;

                root = xNew;
                iterations++;
            }
        }

        private void ButtonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                // Перевіряємо, чи вибрано функцію
                if (radioNone.Checked)
                {
                    MessageBox.Show("Будь ласка, виберіть функцію для обчислення", "Не вибрано функцію",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(textBoxA.Text, out double a) ||
                    !double.TryParse(textBoxB.Text, out double b) ||
                    !double.TryParse(textBoxEPS.Text, out double epsilon))
                {
                    MessageBox.Show("Будь ласка, введіть коректні числові значення для a, b та ε",
                                  "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int kmax = 1000; // значення за замовчуванням для МДН

                // Для методу Ньютона перевіряємо Kmax
                if (RadioNewton.Checked)
                {
                    if (!int.TryParse(textBoxKmax.Text, out kmax) || kmax <= 0)
                    {
                        MessageBox.Show("Будь ласка, введіть коректне значення для Kmax (ціле число > 0)",
                                      "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                double root;
                int iterations;

                if (radioMDN.Checked)
                {
                    BisectionMethod(a, b, epsilon, 1000, out root, out iterations);
                }
                else // Newton method
                {
                    double x0 = (a + b) / 2;
                    NewtonMethod(x0, epsilon, kmax, out root, out iterations);
                }

                textBoxRoot.Text = root.ToString("F6");
                textBoxIterations.Text = iterations.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка обчислення: {ex.Message}", "Помилка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Оновлення всіх полів - повертаємо значення за замовчуванням
            textBoxA.Text = "1";
            textBoxB.Text = "2";
            textBoxEPS.Text = "0.0001";
            textBoxKmax.Text = "100";
            textBoxRoot.Text = "";
            textBoxIterations.Text = "";

            // Встановлюємо вибір за замовчуванням
            radioMDN.Checked = true;
            radioNone.Checked = true; // Не вибрано жодної функції

            // Приховуємо Kmax (бо обрано МДН)
            label8.Visible = false;
            textBoxKmax.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Інші обробники подій
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}