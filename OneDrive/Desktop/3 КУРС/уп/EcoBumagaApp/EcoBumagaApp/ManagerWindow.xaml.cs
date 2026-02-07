using EcoBumagaApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace EcoBumagaApp
{
    public partial class ManagerWindow : Window
    {
        private User _currentUser;

        //конструктор окна менеджера
        public ManagerWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeWindow();
        }

        //инициализация окна
        private void InitializeWindow()
        {
            this.Title = $"Менеджер: {_currentUser.FirstName} {_currentUser.LastName}";

            txtManagerName.Text = $"{_currentUser.LastName} {_currentUser.FirstName}";

            txtVersion.Text = $"Версия 1.0 • {DateTime.Now:dd.MM.yyyy}";

            LoadSampleData();
        }

        //обработчик нажатия кнопки выхода
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LogoutUser();
        }

        //обработчик выбора клиента в таблице
        private void dgClients_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            //здесь можно добавить логику обработки выбора клиента
        }

        //загрузка тестовых данных
        private void LoadSampleData()
        {
            dgClients.ItemsSource = new[]
            {
        new { ФИО = "Иванов Иван Иванович", Организация = "ООО 'Ромашка'", Телефон = "+7 (999) 123-45-67", Бонусы = 1500.50m, Заявок = 12, Статус = "Активный" },
        new { ФИО = "Петрова Мария Сергеевна", Организация = "", Телефон = "+7 (999) 765-43-21", Бонусы = 500.00m, Заявок = 5, Статус = "Активный" }
    };
        }



        //выход пользователя из системы
        private void LogoutUser()
        {
            if (ConfirmLogout())
            {
                ReturnToLoginWindow();
            }
        }

        //подтверждение выхода
        private bool ConfirmLogout()
        {
            return MessageBox.Show(
                "Выйти из системы?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        //возврат к окну входа
        private void ReturnToLoginWindow()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            this.Close();
        }
    }

}