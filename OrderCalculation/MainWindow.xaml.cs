using System.Windows;

namespace OrderCalculation
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            string customerName = CustomerNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Пожалуйста, введите имя клиента.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            OrderWindow orderWindow = new OrderWindow(customerName);
            orderWindow.Owner = this;
            bool? result = orderWindow.ShowDialog();

            if (result == true)
            {
                decimal total = orderWindow.TotalAmount;
                ResultLabel.Text = $"✅ Заказ подтверждён!\nКлиент: {customerName}\nСумма: {total} ₽";
                ResultLabel.Foreground = System.Windows.Media.Brushes.DarkGreen;
                OrderHistoryListBox.Items.Add($"• {customerName} — {total} ₽");
            }
            else
            {
                ResultLabel.Text = "❌ Заказ отменён.";
                ResultLabel.Foreground = System.Windows.Media.Brushes.Firebrick;
            }
        }
    }
}