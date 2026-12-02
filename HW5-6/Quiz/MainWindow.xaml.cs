using System.Windows;

namespace Quiz;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Check_Click(object sender, RoutedEventArgs e)
    {
        int score = 0;

        if (Q1Correct.IsChecked == true)
        {
            score += 10;
        }

        if (Q2Correct.IsChecked == true)
        {
            score += 10;
        }

        if (Q3Correct.IsChecked == true)
        {
            score += 10;
        }

        if (Q4Correct.IsChecked == true)
        {
            score += 10;
        }

        int question5 = 0;
        if (Q5Int.IsChecked == true)
        {
            question5 += 5;
        }

        if (Q5Double.IsChecked == true)
        {
            question5 += 5;
        }

        if (Q5String.IsChecked == true)
        {
            question5 -= 5;
        }

        if (Q5Bool.IsChecked == true)
        {
            question5 -= 5;
        }

        if (question5 < 0)
        {
            question5 = 0;
        }

        int question6 = 0;
        if (Q6Plus.IsChecked == true)
        {
            question6 += 5;
        }

        if (Q6Minus.IsChecked == true)
        {
            question6 += 5;
        }

        if (Q6Mul.IsChecked == true)
        {
            question6 += 5;
        }

        if (Q6Div.IsChecked == true)
        {
            question6 += 5;
        }

        if (Q6Percent.IsChecked == true)
        {
            question6 -= 5;
        }

        if (question6 < 0)
        {
            question6 = 0;
        }

        score += question5;
        score += question6;

        Result.Text = $"Очки: {score} из 70";
    }
}
