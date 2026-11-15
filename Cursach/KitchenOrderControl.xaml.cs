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
    /// Логика взаимодействия для KitchenOrderControl.xaml
    /// </summary>
    public partial class KitchenOrderControl : UserControl
    {
        public COrder OrderData { get; private set; }

        public KitchenOrderControl()
        {
            InitializeComponent();
        }
        public void SetData(COrder order)
        {
            OrderData = order;
            OrderIdText.Text = $"Заказ #{order.Id}";
            string itemsStr = string.Join("\n", order.Items.Select(i => $"{i.Item.Name} x{i.Quantity}"));
            OrderItemsText.Text = itemsStr;
            UpdateTimerUI();
        }

        public void UpdateTimerUI()
        {
            if (OrderData == null) return;

            OrderStatusText.Text = OrderData.Status;
            TimeLeftText.Text = $"Осталось: {Math.Ceiling(OrderData.TimeLeft)} сек.";
            if (OrderData.TotalTimeToServe > 0)
            {
                double percent = (1 - (OrderData.TimeLeft / OrderData.TotalTimeToServe)) * 100;
                OrderProgressBar.Value = percent;
            }
        }
}
}
