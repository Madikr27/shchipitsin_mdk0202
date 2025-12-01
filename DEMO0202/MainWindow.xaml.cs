using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DEMO0202
{
    public partial class MainWindow : Window
    {
        DEMO0202Entities db = new DEMO0202Entities();

        public MainWindow()
        {
            InitializeComponent();

            // Установка фокуса на поле логина при загрузке
            Loaded += (s, e) => TB_Login.Focus();

            // Обработка нажатия Enter в поле логина
            TB_Login.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                    TB_Password.Focus();
            };

            // Обработка нажатия Enter в поле пароля
            TB_Password.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                    BTN_Auth_Click(s, e);
            };
        }

        private void BTN_Auth_Click(object sender, RoutedEventArgs e)
        {
            string login = TB_Login.Text.Trim();
            string password = TB_Password.Password; // Используем PasswordBox

            // Валидация полей
            if (string.IsNullOrWhiteSpace(login))
            {
                ShowError("Введите логин");
                TB_Login.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль");
                TB_Password.Focus();
                return;
            }

            try
            {
                // Проверяем пользователя в базе данных
                var user = db.users.FirstOrDefault(u => u.login == login && u.password == password);

                if (user != null)
                {
                    // Проверяем роль пользователя
                    switch (user.id_role)
                    {
                        case 1: // Админ
                            Admin adminWindow = new Admin();
                            adminWindow.Show();
                            this.Close();
                            break;

                        case 2: // Менеджер
                            Manager managerWindow = new Manager();
                            managerWindow.Show();
                            this.Close();
                            break;

                        case 3: // Партнёр
                            // Ищем партнера по логину или другим данным
                            var partner = db.partners_.FirstOrDefault(p => p.name.Contains(login) || p.email == login);
                            int partnerId = partner?.id ?? user.id;

                            Partner partnerWindow = new Partner(partnerId);
                            partnerWindow.Show();
                            this.Close();
                            break;

                        default:
                            ShowError("Неизвестная роль пользователя.");
                            break;
                    }
                }
                else
                {
                    ShowError("Неверный логин или пароль.");
                    TB_Password.Password = "";
                    TB_Password.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}