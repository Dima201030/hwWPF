using System.Text;
using System.Windows;

namespace CheckboxForm;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Введите имя");
            return;
        }

        if (AgreementBox.IsChecked != true)
        {
            MessageBox.Show("Нужно согласие на обработку данных");
            return;
        }

        var directions = new StringBuilder();
        AppendIfChecked(directions, ProgrammingBox);
        AppendIfChecked(directions, MathBox);
        AppendIfChecked(directions, DesignBox);
        AppendIfChecked(directions, RoboticsBox);

        if (directions.Length == 0)
        {
            MessageBox.Show("Выберите хотя бы одно направление");
            return;
        }

        ResultText.Text = $"Заявка принята: {NameBox.Text.Trim()}. Направления: {directions}.";
    }

    private static void AppendIfChecked(StringBuilder builder, System.Windows.Controls.CheckBox box)
    {
        if (box.IsChecked == true)
        {
            if (builder.Length > 0)
            {
                builder.Append(", ");
            }

            builder.Append(box.Content);
        }
    }
}
