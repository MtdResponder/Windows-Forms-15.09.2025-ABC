using System;
using System.Windows.Forms;

namespace WinFormsBasics
{
    public partial class Form1 : Form
    {
        private int counter = 0;

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();

            cmbOperation.Items.AddRange(new string[] { "+", "-", "*", "/" });
            cmbOperation.SelectedIndex = 0;
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            counter++;
            lblCounter.Text = $"Счётчик: {counter}";
        }

        private void btnHideText_Click(object? sender, EventArgs e)
        {
            lblText.Visible = false;
        }

        private void btnShowText_Click(object? sender, EventArgs e)
        {
            lblText.Visible = true;
        }

        private void btnCalc_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtA.Text, out double a) || !double.TryParse(txtB.Text, out double b))
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string op = cmbOperation.SelectedItem?.ToString() ?? "+";
            double result;

            try
            {
                result = op switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => b == 0 ? throw new DivideByZeroException() : a / b,
                    _ => a + b
                };
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Деление на ноль невозможно!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string record = $"{a} {op} {b} = {result}";
            lstHistory.Items.Add(record);
            lstHistory.TopIndex = lstHistory.Items.Count - 1;
        }
    }
}
