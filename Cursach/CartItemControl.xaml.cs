using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cursach
{
    /// <summary>
    /// Логика взаимодействия для CartItemControl.xaml
    /// </summary>
    public partial class CartItemControl : UserControl
    {
        public CCartItem CartItemData { get; private set; }
        public event Action<CCartItem> OnPlusClicked;
        public event Action<CCartItem> OnMinusClicked;
        public event Action<CItem> OnDeleteClicked;
        public CartItemControl()
        {
            InitializeComponent();
        }
        public void SetData(CCartItem item)
        {
            CartItemData = item;
            NameText.Text = item.Item.Name; 
            string addonsText = "";
            if (item.SelectedAddons.Count > 0)
            {
                addonsText = string.Join(", ", item.SelectedAddons.Select(a => a.Name));
                PriceText.Text = $"{item.Item.Price} руб. + {addonsText}";
            }
            else
            {
                PriceText.Text = $"{item.Item.Price} руб.";
            }
            QtyText.Text = item.Quantity.ToString();
            TotalText.Text = $"{item.TotalPrice} руб.";
        }
        private void Plus_Click(object sender, RoutedEventArgs e) => OnPlusClicked?.Invoke(CartItemData);
        private void Minus_Click(object sender, RoutedEventArgs e) => OnMinusClicked?.Invoke(CartItemData);
        private void Delete_Click(object sender, RoutedEventArgs e) => OnDeleteClicked?.Invoke(CartItemData.Item);

    }
}
