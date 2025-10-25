using System;
using Microsoft.Maui.Controls;

namespace CalculatorApp.Views
{
    public partial class ScientificPage : ContentPage
    {
        private string currentInput = "";       // Yazılan sayıyı saklar
        private double storedValue = 0;         // İşlemler için önceden girilen değeri saklar
        private string currentOperator = null;  // Geçerli operatörü depolar (+, -, *, /)
        private bool isNewInput = true;         // Bir sonraki numara yeni mi diye takip eder

        public ScientificPage()
        {
            InitializeComponent();
            Display.Text = "0";
        }

        // sayı butonları (0-9, .)
        private void OnNumberClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Text;

            if (isNewInput)
            {
                currentInput = number;
                isNewInput = false;
            }
            else
            {
                currentInput += number;
            }

            Display.Text = currentInput;
        }

        // Basit operasyonlar butonları (+, -, *, /)
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string op = button.Text;

            if (double.TryParse(currentInput, out double num))
            {
                storedValue = num;
                currentOperator = op;
                isNewInput = true;
            }
        }

        // Eşittir butonu
        private void OnEqualsClicked(object sender, EventArgs e)
        {
            if (double.TryParse(currentInput, out double num))
            {
                double result = 0;

                switch (currentOperator)
                {
                    case "+": result = storedValue + num; break;
                    case "-": result = storedValue - num; break;
                    case "*": result = storedValue * num; break;
                    case "/": result = storedValue / num; break;
                    default: result = num; break;
                }

                Display.Text = result.ToString();
                currentInput = result.ToString();
                isNewInput = true;
                currentOperator = null;
            }
        }

        // Bilimsel fonksiyonlar (sin, cos, tan, sqrt, etc.)
        private void OnFunctionClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string func = button.Text;

            if (double.TryParse(currentInput, out double num))
            {
                double result = func switch
                {
                    "sin" => Math.Sin(num),
                    "cos" => Math.Cos(num),
                    "tan" => Math.Tan(num),
                    "sqrt" => Math.Sqrt(num),
                    "square" => Math.Pow(num, 2),
                    "cube" => Math.Pow(num, 3),
                    "exp" => Math.Exp(num),
                    "reciprocal" => 1 / num,
                    "log10" => Math.Log10(num),
                    "ln" => Math.Log(num),
                    _ => num
                };

                Display.Text = result.ToString();
                currentInput = result.ToString();
                isNewInput = true;
            }
        }

        // Temizle butonu
        private void OnClearClicked(object sender, EventArgs e)
        {
            Display.Text = "0";    // Display temizler
            currentInput = "";     // input buffer temizler
            storedValue = 0;       // depolanan değeri resetler
            currentOperator = null; // operatorü temizler
            isNewInput = true;      // sonraki rakam yeni olur
        }
    }
}
