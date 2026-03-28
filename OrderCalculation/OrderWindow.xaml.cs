using System.Collections.Generic;
using System.Windows;

namespace OrderCalculation
{
    public partial class OrderWindow : Window
    {
        public decimal TotalAmount { get; private set; }
        private DetailsWindow _detailsWindow;

        private const decimal EspressoPrice = 150m;
        private const decimal CroissantPrice = 120m;
        private const decimal CheesecakePrice = 250m;

        public OrderWindow(string customerName)
        {
            InitializeComponent();
            GreetingLabel.Text = $"Добро пожаловать, {customerName}!\nВыберите, что вам угодно:";
        }

        private List<string> GetSelectedItems()
        {
            var items = new List<string>();
            if (EspressoCheck.IsChecked == true) items.Add($"☕ Эспрессо — {EspressoPrice} ₽");
            if (CroissantCheck.IsChecked == true) items.Add($"🥐 Круассан — {CroissantPrice} ₽");
            if (CheesecakeCheck.IsChecked == true) items.Add($"🍰 Чизкейк — {CheesecakePrice} ₽");
            return items;
        }

        private decimal CalcTotal()
        {
            decimal total = 0;
            if (EspressoCheck.IsChecked == true) total += EspressoPrice;
            if (CroissantCheck.IsChecked == true) total += CroissantPrice;
            if (CheesecakeCheck.IsChecked == true) total += CheesecakePrice;
            return total;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (GetSelectedItems().Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы одну позицию!",
                                "Пустой заказ",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            TotalAmount = CalcTotal();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedItems();

            if (_detailsWindow != null && _detailsWindow.IsLoaded)
            {
                _detailsWindow.UpdateItems(selected, CalcTotal());
                _detailsWindow.Activate();
                return;
            }

            _detailsWindow = new DetailsWindow(selected, CalcTotal());
            _detailsWindow.Owner = this;
            _detailsWindow.Left = this.Left + this.Width + 10;
            _detailsWindow.Top = this.Top;
            _detailsWindow.Show(); // немодальный режим
        }
    }
}