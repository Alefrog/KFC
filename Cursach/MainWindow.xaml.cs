using Microsoft.Win32;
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
        private CMenuManager menu = new CMenuManager();
        private CCashierManager cashier = new CCashierManager();
        public MainWindow()
        {
            InitializeComponent();
            string imagesPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!System.IO.Directory.Exists(imagesPath))
            {
                System.IO.Directory.CreateDirectory(imagesPath);
            }
            SubscribeEvents();
        }
        private void SubscribeEvents()
        {
            menu.ItemAdded += (newItem) =>
            {
                MenuListBox.Items.Add(newItem);
                    MenuListBox.Items.Refresh();
            };
            menu.ItemModified += (newItem, index) =>
            {
                MenuListBox.Items[index] = newItem;
                MenuListBox.Items.Refresh();
            };
            menu.ItemDeleted += (index) =>
            { MenuListBox.Items.RemoveAt(index); };
            cashier.ItemRemoved += (cartItem) => 
            {
                var existingControl = CartListBox.Items.Cast<CartItemControl>().FirstOrDefault(x => x.CartItemData.Item == cartItem.Item);

                if (existingControl != null)
                {
                    if (cartItem.Quantity <= 0)
                    {
                        CartListBox.Items.Remove(existingControl);
                    }
                    else
                    {
                        existingControl.SetData(cartItem);
                    }
                }

            };
            cashier.ItemAddedToCart += (cartItem) =>
            {
                var existingControl = CartListBox.Items.Cast<CartItemControl>().FirstOrDefault(x => x.CartItemData.Item == cartItem.Item);

                if (existingControl != null)
                {
                    existingControl.SetData(cartItem);
                }
                else
                {
                    var newControl = new CartItemControl();
                    newControl.SetData(cartItem);
                    newControl.OnPlusClicked += (item) => cashier.AddItem(item);
                    newControl.OnMinusClicked += (item) => cashier.RemoveItem(item);
                    newControl.OnDeleteClicked += (item) => cashier.RemoveItemCompletely(item);
                    CartListBox.Items.Add(newControl);
                }
            };
            cashier.TotalPriceChanged += (price) => { TotalPriceText.Text = $"Итого: {price}руб."; };
            cashier.CartCleared += CartCleared;
        }
        private void SaveItem(object sender, RoutedEventArgs e)
        {
            if (ItemName.Text.Length > 0 && ItemDescription.Text.Length > 0 && ItemImage.Source != null && ItemPrice.Text.Length > 0 && int.TryParse(ItemPrice.Text, out int price) && ItemCategory.SelectedItem!= null)
            {
                menu.AddItem(ItemName.Text, ItemDescription.Text, price, ((ComboBoxItem)ItemCategory.SelectedItem).Content.ToString());
                ItemName.Text = "";
                ItemDescription.Text = "";
                ItemCategory.SelectedItem = null;
                ItemPrice.Text = "";
                ItemImage.Source = null;
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены, причём корректно!");
            }
        }
        private void DownloadImageItem(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Выберите картинку для товара";
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;";

            if (dlg.ShowDialog() == true)
            {
                menu.ChooseImage(SaveImageToResources(dlg.FileName));
                string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, menu.currentImagePath);
                ItemImage.Source = new BitmapImage(new Uri(fullPath));
            }
        }
        private void ModificateItem(object sender, RoutedEventArgs e)
        {
            if (ItemName.Text.Length > 0 && ItemDescription.Text.Length > 0 && ItemImage.Source != null && ItemPrice.Text.Length > 0 && int.TryParse(ItemPrice.Text, out int price) && ItemCategory.SelectedItem != null)
            {
                if (menu.currentImagePath == null && MenuListBox.SelectedItem is CItem oldItem)
                {
                    menu.ChooseImage(oldItem.ImageName);
                }
                menu.ModificateItem(ItemName.Text, ItemDescription.Text, price, ((ComboBoxItem)ItemCategory.SelectedItem).Content.ToString());
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены, причём корректно!");
            }
        }
        private void SaveMenu(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Title = "Сохранить меню";
            dlg.Filter = "JSON Files|*.json";
            dlg.FileName = "menu.json";
            if (dlg.ShowDialog() == true)
            {
                CJsonMenuSaver saver = new CJsonMenuSaver();
                List<CItem> items = new List<CItem>();
                foreach (var item in MenuListBox.Items)
                {
                    items.Add((CItem)item);
                }
                saver.Save(items, dlg.FileName);
            }
        }
        private void DownloadMenu(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Загрузить меню";
            dlg.Filter = "JSON Files|*.json";

            if (dlg.ShowDialog() == true)
            {
                CJsonMenuSaver saver = new CJsonMenuSaver();
                List<CItem> loadedItems = saver.Load(dlg.FileName);
                MenuListBox.Items.Clear();
                foreach (var item in loadedItems)
                {
                    menu.menuItems.AddItem(item);
                    MenuListBox.Items.Add(item);
                }
            }
            LoadMenuCashier();
        }
        private string SaveImageToResources(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath)) return null;
            string imagesPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            string fileName = System.IO.Path.GetFileName(sourcePath);
            string destPath = System.IO.Path.Combine(imagesPath, fileName);
            System.IO.File.Copy(sourcePath, destPath, true);
            return System.IO.Path.Combine("Images", fileName);
        }
        private void DeleteItem(object sender, RoutedEventArgs e)
        {
            menu.DeleteItemByIndex();
        }
        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuListBox.SelectedItem is CItem selectedItem)
            {
                menu.SetSelectedItemIndex(MenuListBox.SelectedIndex);

                ItemName.Text = selectedItem.Name;
                ItemDescription.Text = selectedItem.Description;
                ItemPrice.Text = selectedItem.Price.ToString();
                string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, selectedItem.ImageName);
                ItemImage.Source = new BitmapImage(new Uri(fullPath));
                if (selectedItem is CBurgerItem)
                {
                    ItemCategory.SelectedIndex = 0;
                }
                else if (selectedItem is CSnackItem)
                {
                    ItemCategory.SelectedIndex = 1;
                }
                else if (selectedItem is CDrinkItem drinkItem)
                {
                    if (drinkItem.isCold)
                    {
                        ItemCategory.SelectedIndex = 3;
                    }
                    else
                    {
                        ItemCategory.SelectedIndex = 2;
                    }
                }
            }
        }

        // за этой чертой идёт часть окна кассы

        private void CartCleared()
        {
            CartListBox.Items.Clear();
        }
        private void LoadMenuCashier()
        {
            PanelBurgers.Children.Clear();
            PanelSnacks.Children.Clear();
            PanelHotDrinks.Children.Clear();
            PanelColdDrinks.Children.Clear();
            foreach (var item in menu.menuItems.GetAllItems())
            {
                var card = new FoodItemControl();
                card.SetItemData(item);
                card.OnItemClicked += (c) =>
                {
                    cashier.AddItem(c.ItemData);
                };
                if (item is CBurgerItem)
                    PanelBurgers.Children.Add(card);
                else if (item is CSnackItem)
                    PanelSnacks.Children.Add(card);
                else if (item is CDrinkItem drink)
                {
                    if (drink.isCold)
                        PanelColdDrinks.Children.Add(card);
                    else
                        PanelHotDrinks.Children.Add(card);
                }
            }
        }
        private void ScrollToBurgers_Click(object sender, RoutedEventArgs e)
        {
            SectionBurgers.BringIntoView();
        }

        private void ScrollToSnacks_Click(object sender, RoutedEventArgs e)
        {
            SectionSnacks.BringIntoView();
        }

        private void ScrollToHotDrinks_Click(object sender, RoutedEventArgs e)
        {
            SectionHotDrinks.BringIntoView();
        }

        private void ScrollToColdDrinks_Click(object sender, RoutedEventArgs e)
        {
            SectionColdDrinks.BringIntoView();
        }

    }
}