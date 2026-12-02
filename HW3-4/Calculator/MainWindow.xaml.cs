using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Calculator;

public partial class MainWindow : Window
{
    private readonly StringBuilder expression = new("0");

    private StateCalculator state;

    private enum StateCalculator
    {
        Start,
        LasDigit,
        LasOperator
    }

    public MainWindow()
    {
        InitializeComponent();
        state = StateCalculator.Start;
        mathExpressionTextBlock.Text = expression.ToString();
    }

    private void Button_Add_Digit(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var symbol = ((string)button.CommandParameter)[0];

            if (char.IsDigit(symbol))
            {
                if (state == StateCalculator.Start)
                {
                    if (symbol == '0')
                    {
                        return;
                    }

                    expression.Clear();
                    expression.Append(symbol);
                    state = StateCalculator.LasDigit;
                }
                else
                {
                    expression.Append(symbol);
                    state = StateCalculator.LasDigit;
                }
            }
            else
            {
                if (state == StateCalculator.LasOperator)
                {
                    return;
                }

                expression.Append(symbol);
                state = StateCalculator.LasOperator;
            }

            mathExpressionTextBlock.Text = expression.ToString();
        }
    }

    private void Button_Solve_Expression(object sender, RoutedEventArgs e)
    {
        try
        {
            long value = Solve(expression.ToString());
            expression.Clear();
            expression.Append(value.ToString());
            state = StateCalculator.LasDigit;
            mathExpressionTextBlock.Text = expression.ToString();
        }
        catch (DivideByZeroException)
        {
            ShowError("Деление на ноль");
        }
        catch (OverflowException)
        {
            ShowError("Переполнение");
        }
        catch (FormatException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void Button_Clear_Click(object sender, RoutedEventArgs e)
    {
        expression.Clear();
        expression.Append('0');
        state = StateCalculator.Start;
        mathExpressionTextBlock.Text = expression.ToString();
    }

    private void ShowError(string message)
    {
        mathExpressionTextBlock.Text = message;
        expression.Clear();
        expression.Append('0');
        state = StateCalculator.Start;
    }

    private static long Solve(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        long current = 0;
        long last = 0;
        long result = 0;
        char op = '+';
        bool hasDigit = false;

        checked
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsDigit(c))
                {
                    current = current * 10 + (c - '0');
                    hasDigit = true;
                }
                else if (c != ' ')
                {
                    if (!hasDigit)
                    {
                        throw new FormatException("В выражении не хватает числа");
                    }

                    Apply(ref result, ref last, op, current);
                    op = c;
                    current = 0;
                    hasDigit = false;
                }
            }

            if (!hasDigit)
            {
                throw new FormatException("Выражение не закончено");
            }

            Apply(ref result, ref last, op, current);
            return result + last;
        }
    }

    private static void Apply(ref long result, ref long last, char op, long current)
    {
        if (op == '+')
        {
            result += last;
            last = current;
        }
        else if (op == '-')
        {
            result += last;
            last = -current;
        }
        else if (op == '*')
        {
            last *= current;
        }
        else if (op == '/')
        {
            if (current == 0)
            {
                throw new DivideByZeroException();
            }

            last /= current;
        }
        else
        {
            throw new FormatException("Неизвестный оператор");
        }
    }
}
