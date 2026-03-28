using System.Collections.Generic;
using System.Windows;

namespace OrderCalculation
{
    public partial class DetailsWindow : Window
    {
        public DetailsWindow(List<string> items, decimal total)
        {
            InitializeComponent();
            UpdateItems(items, total);
        }

        public void UpdateItems(List<string> items, decimal total)
        {
            ItemsListBox.Items.Clear();

            if (items.Count == 0)
            {
                ItemsListBox.Items.Add("— ничего не выбрано —");
                TotalLabel.Text = string.Empty;
            }
            else
            {
                foreach (var item in items)
                    ItemsListBox.Items.Add(item);

                TotalLabel.Text = $"Итого: {total} ₽";
            }
        }
    }
}