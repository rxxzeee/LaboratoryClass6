using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;

namespace LaboratoryClass6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            // Перевіряємо, чи введено коректне число і чи воно більше нуля
            if (double.TryParse(RadiusTextBox.Text, out double radius) && radius > 0)
            {
                // Виконуємо обчислення за допомогою класу Math
                double perimeter = 2 * Math.PI * radius;
                double area = Math.PI * Math.Pow(radius, 2);

                // Виводимо результати, округлюючи до 2 знаків після коми для краси
                PerimeterTextBlock.Text = $"Периметр (довжина кола): {Math.Round(perimeter, 2)}";
                AreaTextBlock.Text = $"Площа клумби: {Math.Round(area, 2)}";
            }
            else
            {
                // Показуємо повідомлення про помилку, якщо ввід некоректний
                MessageBox.Show("Будь ласка, введіть коректне додатнє число для радіуса.",
                                "Помилка вводу",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }
    }
}