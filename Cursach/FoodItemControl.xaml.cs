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
    /// Логика взаимодействия для FoodItemControl.xaml
    /// </summary>
    public partial class FoodItemControl : UserControl
    {
        public Action<FoodItemControl> OnItemClicked;
        public CItem ItemData { get; private set; }
        public FoodItemControl()
        {
            InitializeComponent();
        }
        public void SetItemData(CItem item)
        {
            ItemData = item;
            ItemName.Text = item.Name;
            ItemPrice.Text = item.Price.ToString() + " руб.";
            if (!string.IsNullOrEmpty(item.ImageName))
            {
                string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.ImageName);
                if (System.IO.File.Exists(fullPath))
                {
                    ItemImage.Source = new BitmapImage(new Uri(fullPath));
                }
            }
            else
            {
                ItemImage.Source = null;
            }
        }

        private void Clyack(object sender, RoutedEventArgs e)
        {
            OnItemClicked?.Invoke(this);
        }
    }
}
