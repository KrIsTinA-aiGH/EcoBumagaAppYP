using EcoBumagaApp.Models;
using System.Windows;

namespace EcoBumagaApp
{
    public partial class AccountantWindow : Window
    {
        private User _currentUser;

        //конструктор окна бухгалтера
        public AccountantWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeWindow();
        }

        //инициализация окна
        private void InitializeWindow()
        {
            this.Title = $"Бухгалтер: {_currentUser.FirstName} {_currentUser.LastName}";


            txtAccountantName.Text = $"{_currentUser.LastName} {_currentUser.FirstName}";
        }

        //обработчик нажатия кнопки выхода
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LogoutUser();
        }

        private void LogoutUser()
        {
            //показываем диалог подтверждения выхода
            var result = MessageBox.Show(
                "Выйти из системы?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            //если пользователь подтвердил — закрываем текущее окно и открываем окно входа
            if (result == MessageBoxResult.Yes)
            {
                ReturnToLoginWindow();
            }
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