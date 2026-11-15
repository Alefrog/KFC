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
        public MainWindow()
        {
            InitializeComponent();
            string imagesPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!System.IO.Directory.Exists(imagesPath))
            {
                System.IO.Directory.CreateDirectory(imagesPath);
            }
        }
        private void SaveItem(object sender, RoutedEventArgs e)
        {
            if (ItemName.Text.Length > 0 && ItemDescription.Text.Length > 0 && ItemImage.Source != null && ItemPrice.Text.Length > 0 && int.TryParse(ItemPrice.Text, out int price) && ItemCategory.SelectedItem!= null)
            {
                menu.AddItem(ItemName.Text, ItemDescription.Text, price, ItemCategory.SelectedItem.ToString());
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
                ItemImage.Source = new BitmapImage(new Uri(menu.currentImagePath));
            }
        }
        private void ModificateItem(object sender, RoutedEventArgs e)
        {
            if (ItemName.Text.Length > 0 && ItemDescription.Text.Length > 0 && ItemImage.Source != null && ItemPrice.Text.Length > 0 && int.TryParse(ItemPrice.Text, out int price) && ItemCategory.SelectedItem != null)
            {
                menu.ModificateItem(ItemName.Text, ItemDescription.Text, price, ItemCategory.);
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
            }
        }
        private void DownloadMenu(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Загрузить меню";
            dlg.Filter = "JSON Files|*.json";

            if (dlg.ShowDialog() == true)
            {
            }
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
    }
}