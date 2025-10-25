using System;
using Microsoft.Maui.Controls;

namespace CalculatorApp.Views
{
    public partial class StandardPage : ContentPage
    {
        string currentEntry = "";
        string operatorUsed = "";
        double firstNumber = 0;

        public StandardPage()
        {
            InitializeComponent();
        }

        private void OnNumberClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            currentEntry += button.Text;
            Display.Text = currentEntry;
        }

        private void OnOperatorClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (double.TryParse(currentEntry, out double num))
            {
                firstNumber = num;
                operatorUsed = button.Text;
                currentEntry = "";
            }
        }

        private void OnEqualsClicked(object sender, EventArgs e)
        {
            if (double.TryParse(currentEntry, out double secondNumber))
            {
                double result = 0;

                try
                {
                    switch (operatorUsed)
                    {
                        case "+": result = firstNumber + secondNumber; break;
                        case "-": result = firstNumber - secondNumber; break;
                        case "*": result = firstNumber * secondNumber; break;
                        case "/":
                            if (secondNumber == 0)
                                throw new DivideByZeroException();
                            result = firstNumber / secondNumber;
                            break;
                    }

                    Display.Text = result.ToString();
                    currentEntry = result.ToString();
                }
                catch (DivideByZeroException)
                {
                    Display.Text = "Error";
                    currentEntry = "";
                }
            }
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            currentEntry = "";
            firstNumber = 0;
            operatorUsed = "";
            Display.Text = "";
        }
    }
}
