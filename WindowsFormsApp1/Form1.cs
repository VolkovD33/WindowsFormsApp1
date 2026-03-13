using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private ListBox listBox;
        private Label labelResult;

        public Form1()
        {
            InitializeComponent(); // Это вызов метода из Form1.Designer.cs
            SetupCustomControls();  // Наш метод для добавления элементов
            SetupEventHandlers();
        }

        private void SetupCustomControls()
        {
            // Создание элементов управления
            textBox1 = new TextBox
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(150, 23),
                Text = "0"
            };

            listBox = new ListBox
            {
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(150, 80),
                Items = { "sin(x)", "cos(x)", "x^2", "sqrt(x)", "|x|" }
            };

            labelResult = new Label
            {
                Location = new System.Drawing.Point(20, 150),
                Size = new System.Drawing.Size(100, 23),
                Text = "Результат = 0"
            };

            textBox2 = new TextBox
            {
                Location = new System.Drawing.Point(20, 180),
                Size = new System.Drawing.Size(150, 23),
                ReadOnly = true,
                Text = "0"
            };

            textBox3 = new TextBox
            {
                Location = new System.Drawing.Point(20, 210),
                Size = new System.Drawing.Size(150, 23),
                ReadOnly = true,
                Text = "0"
            };

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[] {
                textBox1, listBox, labelResult, textBox2, textBox3
            });
        }

        private void SetupEventHandlers()
        {
            textBox1.TextChanged += OnInputChanged;
            listBox.SelectedIndexChanged += OnInputChanged;
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            CalculateAndDisplayResult();
        }

        private void CalculateAndDisplayResult()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    textBox2.Text = "0";
                    textBox3.Text = "0";
                    labelResult.Text = "Результат = 0";
                    return;
                }

                double x = Convert.ToDouble(textBox1.Text);
                double result = 0;

                if (listBox.SelectedItem == null)
                {
                    textBox2.Text = "0";
                    textBox3.Text = "0";
                    labelResult.Text = "Результат = 0";
                    return;
                }

                string selectedFunction = listBox.SelectedItem.ToString();

                switch (selectedFunction)
                {
                    case "sin(x)":
                        result = Math.Sin(x);
                        break;
                    case "cos(x)":
                        result = Math.Cos(x);
                        break;
                    case "x^2":
                        result = x * x;
                        break;
                    case "sqrt(x)":
                        if (x < 0)
                        {
                            MessageBox.Show("Корень из отрицательного числа не вычисляется",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        result = Math.Sqrt(x);
                        break;
                    case "|x|":
                        result = Math.Abs(x);
                        break;
                }

                textBox2.Text = result.ToString();
                textBox3.Text = result.ToString();
                labelResult.Text = $"Результат = {result}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректное число",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}