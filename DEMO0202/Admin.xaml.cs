using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DEMO0202
{
    public partial class Admin : Window
    {
        private DEMO0202Entities db = new DEMO0202Entities();

        public class OrderViewModel
        {
            public int id { get; set; }
            public string PartnerName { get; set; }
            public DateTime? CreatedDate { get; set; }
            public string Status { get; set; }
            public decimal TotalCost { get; set; }
        }

        public Admin()
        {
            InitializeComponent();
            LoadStatistics();
            LoadUsers();
            LoadPartners();
            LoadRecentOrders();
        }

        private void LoadStatistics()
        {
            try
            {
                // Общее количество заказов
                var totalOrders = db.order.Count();
                TbTotalOrders.Text = totalOrders.ToString();

                // Общее количество партнеров
                var totalPartners = db.partners_.Count();
                TbTotalPartners.Text = totalPartners.ToString();

                // Общее количество продуктов
                var totalProducts = db.products_.Count();
                TbTotalProducts.Text = totalProducts.ToString();

                // Общий доход (сумма всех заказов)
                var totalRevenue = db.order
                    .SelectMany(o => o.structure_order)
                    .Sum(item => (item.agreed_price ?? 0) * (item.quantity ?? 0));
                TbTotalRevenue.Text = $"{totalRevenue:N2} ₽";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void LoadUsers()
        {
            try
            {
                var users = db.users.Include("role").ToList();
                LvUsers.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private void LoadPartners()
        {
            try
            {
                var partners = db.partners_.Include("type_partner_").ToList();
                LvPartners.ItemsSource = partners;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}");
            }
        }

        private void LoadRecentOrders()
        {
            try
            {
                var recentOrders = db.order.Include("partners_").Include("status_order").Include("structure_order").OrderByDescending(o => o.created_date).Take(10).ToList()
                    .Select(o => new OrderViewModel
                    {
                        id = o.id,
                        PartnerName = o.partners_?.name,
                        CreatedDate = o.created_date,
                        Status = o.status_order?.name,
                        TotalCost = o.structure_order.Sum(item =>
                            Convert.ToDecimal(item.agreed_price ?? 0) * (item.quantity ?? 0))
                    })
                    .ToList();

                LvRecentOrders.ItemsSource = recentOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is users user)
            {
                try
                {
                    editUser editWindow = new editUser(user.id, "user");
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadUsers(); // Обновляем список после редактирования
                        LoadStatistics(); // Обновляем статистику
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия редактора: {ex.Message}");
                }
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Для нового пользователя передаем ID = 0
                editUser editWindow = new editUser(0, "user", true);
                if (editWindow.ShowDialog() == true)
                {
                    LoadUsers(); // Обновляем список после добавления
                    LoadStatistics(); // Обновляем статистику
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия редактора: {ex.Message}");
            }
        }

        private void BtnRefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void BtnEditPartner_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is partners_ partner)
            {
                try
                {
                    editUser editWindow = new editUser(partner.id, "partner");
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadPartners(); // Обновляем список после редактирования
                        LoadStatistics(); // Обновляем статистику
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия редактора: {ex.Message}");
                }
            }
        }

        private void BtnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Для нового партнера передаем ID = 0
                editUser editWindow = new editUser(0, "partner", true);
                if (editWindow.ShowDialog() == true)
                {
                    LoadPartners(); // Обновляем список после добавления
                    LoadStatistics(); // Обновляем статистику
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия редактора: {ex.Message}");
            }
        }

        private void BtnRefreshPartners_Click(object sender, RoutedEventArgs e)
        {
            LoadPartners();
        }

        private void BtnViewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is OrderViewModel order)
            {
                try
                {
                    Order orderWindow = new Order(order.id);
                    orderWindow.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия заказа: {ex.Message}");
                }
            }
        }

        private void BtnRefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            LoadRecentOrders();
            LoadStatistics(); // Обновляем статистику 
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}