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
        private CItem _currentSheetItem;
        private System.Windows.Threading.DispatcherTimer _kitchenTimer;
        private CAddLogger _logger = new CAddLogger();
        private CJsonMenuSaver _menuSaver = new CJsonMenuSaver();
        public MainWindow()
        {
            InitializeComponent();
            _kitchenTimer = new System.Windows.Threading.DispatcherTimer();
            _kitchenTimer.Interval = TimeSpan.FromSeconds(1);
            _kitchenTimer.Tick += KitchenTimer_Tick;
            _kitchenTimer.Start();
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
                _logger.Log("Из корзины убрана позиция" + existingControl);
            };
            cashier.ItemAddedToCart += (cartItem) =>
            {
                var existingControl = CartListBox.Items.Cast<CartItemControl>() .FirstOrDefault(x => x.CartItemData.Item == cartItem.Item && x.CartItemData.SelectedAddons.Count == cartItem.SelectedAddons.Count && x.CartItemData.SelectedAddons.All(a => cartItem.SelectedAddons.Contains(a)));
                if (existingControl != null)
                {
                    existingControl.SetData(cartItem);
                }
                else
                {
                    var newControl = new CartItemControl();
                    newControl.SetData(cartItem);
                    newControl.OnPlusClicked += (item) => cashier.IncreaseItemQuantity(cartItem);
                    newControl.OnMinusClicked += (item) => cashier.DecreaseItemQuantity(cartItem);
                    newControl.OnDeleteClicked += (item) => cashier.RemoveItemCompletely(cartItem.Item);
                    CartListBox.Items.Add(newControl);
                }
                _logger.Log($"В корзину добавлен: {cartItem.Item.Name} x{cartItem.Quantity}");
            };
            cashier.TotalPriceChanged += (price) => { TotalPriceText.Text = $"Итого: {price}руб."; };
            cashier.CartCleared += CartCleared;
            cashier.OrderCreated += (order) =>
            {
                var control = new KitchenOrderControl();
                control.SetData(order);
                CookingListBox.Items.Add(control);
                _logger.Log($"Создан заказ #{order.Id} на сумму {order.Items.Sum(i => i.TotalPrice)} руб.");
            };
            _logger.OnLogMessage += (msg) =>
            {
                LogListBox.Items.Insert(0, msg);
            };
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
            _logger.Log("Корзина очищена. Сформирован заказ.");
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
                    OpenBottomSheet(c.ItemData);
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
        private void ShowBottomSheet()
        {
            BottomSheet.Visibility = Visibility.Visible;
            var transform = (TranslateTransform)BottomSheet.RenderTransform;
            transform.Y = 400;

            var anim = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 400,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut }
            };

            transform.BeginAnimation(TranslateTransform.YProperty, anim);
        }

        private void CloseBottomSheet_Click(object sender, RoutedEventArgs e)
        {
            var transform = (TranslateTransform)BottomSheet.RenderTransform;

            var anim = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0,
                To = 400,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn }
            };
            anim.Completed += (s, ev) => BottomSheet.Visibility = Visibility.Collapsed;
            transform.BeginAnimation(TranslateTransform.YProperty, anim);
        }

        private void OpenBottomSheet(CItem item)
        {
            _currentSheetItem = item;
            SheetName.Text = item.Name;
            SheetPrice.Text = $"{item.Price} руб.";

            if (!string.IsNullOrEmpty(item.ImageName))
            {
                string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.ImageName);
                SheetImage.Source = new BitmapImage(new Uri(fullPath));
            }

            SheetAddonsPanel.Children.Clear();

            foreach (var group in item.AvailableAddons)
            {
                var header = new TextBlock
                {
                    Text = group.GroupName + (group.IsRequired ? " *" : ""),
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5),
                    Foreground = Brushes.DarkRed
                };
                SheetAddonsPanel.Children.Add(header);

                foreach (var addon in group.AvailableOptions)
                {
                    if (group is CSingleChoiceAddonGroup)
                    {
                        var rb = new RadioButton
                        {
                            Content = $"{addon.Name} (+{addon.Price} руб.)",
                            Tag = addon,
                            GroupName = group.GroupName,
                            Margin = new Thickness(0, 2, 0, 2)
                        };
                        SheetAddonsPanel.Children.Add(rb);
                    }
                    else if (group is CMultiChoiceAddonGroup)
                    {
                        var cb = new CheckBox
                        {
                            Content = $"{addon.Name} (+{addon.Price} руб.)",
                            Tag = addon,
                            Margin = new Thickness(0, 2, 0, 2)
                        };
                        SheetAddonsPanel.Children.Add(cb);
                    }
                }
            }
            ShowBottomSheet();
        }
        private void AddToCartFromSheet_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSheetItem == null) return;
            List<CAddon> selectedAddons = new List<CAddon>();
            foreach (var child in SheetAddonsPanel.Children)
            {
                if (child is CheckBox cb && cb.IsChecked == true)
                    selectedAddons.Add((CAddon)cb.Tag);
                else if (child is RadioButton rb && rb.IsChecked == true)
                    selectedAddons.Add((CAddon)rb.Tag);
            }
            foreach (var group in _currentSheetItem.AvailableAddons)
            {
                if (group.IsRequired)
                {
                    bool hasSelected = selectedAddons.Any(a => group.AvailableOptions.Contains(a));
                    if (!hasSelected)
                    {
                        MessageBox.Show($"Вы обязаны выбрать: {group.GroupName}", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
            }
            cashier.AddItem(_currentSheetItem, selectedAddons);
            CloseBottomSheet_Click(null, null);
        }

        // за этой чертой у нас всё остальное кроме логово (крч готовка и выдача)
        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            cashier.CreateOrder();
        }
        private void KitchenTimer_Tick(object sender, EventArgs e)
        {
            List<KitchenOrderControl> finishedOrders = new List<KitchenOrderControl>();
            foreach (var item in CookingListBox.Items)
            {
                if (item is KitchenOrderControl control && control.OrderData != null)
                {
                    var order = control.OrderData;
                    if (order.Status == "Готовится")
                    {
                        order.TimeLeft--;
                        control.UpdateTimerUI();

                        if (order.TimeLeft <= 0)
                        {
                            order.Status = "Готов";
                            finishedOrders.Add(control);
                            _logger.Log($"Заказ #{order.Id} готов к выдаче!");
                        }
                    }
                }
            }
            foreach (var control in finishedOrders)
            {
                CookingListBox.Items.Remove(control);
                ReadyListBox.Items.Add(control);
                DeliveryListBox.Items.Add(control.OrderData);
            }
        }
        private void IssueOrder_Click(object sender, RoutedEventArgs e)
        {
            if (DeliveryListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ для выдачи!");
                return;
            }
            COrder selectedOrder = null;
            if (DeliveryListBox.SelectedItem is COrder order)
            {
                selectedOrder = order;
            }
            else if (DeliveryListBox.SelectedItem is KitchenOrderControl control)
            {
                selectedOrder = control.OrderData;
            }
            if (selectedOrder == null) return;
            DeliveryListBox.Items.Remove(DeliveryListBox.SelectedItem);
            var readyControl = ReadyListBox.Items.Cast<KitchenOrderControl>()
                .FirstOrDefault(x => x.OrderData == selectedOrder);

            if (readyControl != null)
            {
                ReadyListBox.Items.Remove(readyControl);
            }
            MessageBox.Show($"Заказ #{selectedOrder.Id} выдан клиенту!");
            _logger.Log($"Заказ #{selectedOrder.Id} успешно выдан.");
        }
        // 1 метод оказывается нужен только логам. 1. Я думал больше. А ой простите 2.
        private void ClearLog(object sender, RoutedEventArgs e)
        {
            LogListBox.Items.Clear();
        }
        private void SaveLog(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Text files (*.txt)|*.txt|JSON files (*.json)|*.json";
            dlg.FileName = "History";
            if (dlg.ShowDialog() == true)
            {
                List<string> logs = LogListBox.Items.Cast<string>().ToList();
                System.IO.File.WriteAllLines(dlg.FileName, logs);
                MessageBox.Show("Лог сохранен!");
            }
        }
    }
}