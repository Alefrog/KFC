using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Cursach
{
    public class CMenuManager
    {
        public event Action<CItem> ItemAdded;
        public event Action<CItem, int> ItemModified;
        public event Action<int> ItemDeleted;
        public CMenuItems menuItems { get; private set; } = new CMenuItems();
        public CItem selectedItem { get; private set; }
        public int selectedItemIndex { get; private set; }
        public string currentImagePath { get; private set; }

        public void ChooseImage(string currentImagePath)
        {
            this.currentImagePath = currentImagePath;
        }
        public void AddItem(string ItemName, string ItemDescription, int price, string ItemCategory)
        {
            if (ItemCategory == "Бургер")
            {
                menuItems.AddItem(new CBurgerItem(ItemName, ItemDescription, currentImagePath, price));
                ItemAdded?.Invoke(new CBurgerItem(ItemName, ItemDescription, currentImagePath, price));
            }
            else if (ItemCategory == "Снек")
            {
                menuItems.AddItem(new CSnackItem(ItemName, ItemDescription, currentImagePath, price));
                ItemAdded?.Invoke(new CSnackItem(ItemName, ItemDescription, currentImagePath, price));
            }
            else if (ItemCategory == "Горячий напиток")
            {
                menuItems.AddItem(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, false));
                ItemAdded?.Invoke(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, false));
            }
            else if (ItemCategory == "Холодный напиток")
            {
                menuItems.AddItem(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, true));
                ItemAdded?.Invoke(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, true));
            }
            currentImagePath = null;
        }
        public void ModificateItem(string ItemName, string ItemDescription, int price, string ItemCategory)
        {
            if (currentImagePath == null)
            {
                var oldItem = menuItems.GetAllItems()[selectedItemIndex];
                currentImagePath = oldItem.ImageName;
            }
            if (ItemCategory == "Бургер")
            {
                menuItems.ModificationItem(new CBurgerItem(ItemName, ItemDescription, currentImagePath, price), selectedItemIndex);
                ItemModified?.Invoke(new CBurgerItem(ItemName, ItemDescription, currentImagePath, price), selectedItemIndex);
            }
            else if (ItemCategory == "Снек")
            {
                menuItems.ModificationItem(new CSnackItem(ItemName, ItemDescription, currentImagePath, price), selectedItemIndex);
                ItemModified?.Invoke(new CSnackItem(ItemName, ItemDescription, currentImagePath, price), selectedItemIndex);
            }
            else if (ItemCategory == "Горячий напиток")
            {
                menuItems.ModificationItem(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, false), selectedItemIndex);
                ItemModified?.Invoke(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, false), selectedItemIndex);
            }
            else if (ItemCategory == "Холодный напиток") 
            {
                menuItems.ModificationItem(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, true), selectedItemIndex);
                ItemModified?.Invoke(new CDrinkItem(ItemName, ItemDescription, currentImagePath, price, true), selectedItemIndex);
            }
        } 
        public void SetSelectedItemIndex(int index)
        {
            selectedItemIndex = index;
        }
        public void DeleteItemByIndex() 
        {
            int index = selectedItemIndex;
            menuItems.DeleteItemByIndex(index);
            ItemDeleted?.Invoke(index);
        }
    }
}
