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

namespace Cursach
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CMenuItems menuItems;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void SaveItem(object sender, RoutedEventArgs e)
        {
            if (ItemName.Text.Length > 0 && ItemDescription.Text.Length > 0 && ItemImage.Source != null && ItemPrice.Text.Length > 0 && int.TryParse(ItemPrice.Text, out int price) && ItemCategory.SelectedItem!= null)
            {
                if (ItemCategory.SelectedItem == "Бургер")
                {
                    menuItems.AddItem(new CBurgerItem(ItemName.Name, ItemDescription.Text, "path", price));
                }
                else if (ItemCategory.SelectedItem == "Снек") 
                {
                    menuItems.AddItem(new CSnackItem(ItemName.Name, ItemDescription.Text, "path", price));
                }
                else if (ItemCategory.SelectedItem == "Горячий напиток")
                {
                    menuItems.AddItem(new CDrinkItem(ItemName.Name, ItemDescription.Text, "path", price, false));
                }
                else if (ItemCategory.SelectedItem == "Холодный напиток")
                {
                    menuItems.AddItem(new CDrinkItem(ItemName.Name, ItemDescription.Text, "path", price, true));
                }
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены, причём корректно");
            }
        }
        private void DownloadImageItem(object sender, RoutedEventArgs e)
        {

        }
        private void ModificateItem(object sender, RoutedEventArgs e)
        { 
        
        }
        private void SaveMenu(object sender, RoutedEventArgs e)
        {

        }
        private void DownloadMenu(object sender, RoutedEventArgs e)
        {

        }
    }
}