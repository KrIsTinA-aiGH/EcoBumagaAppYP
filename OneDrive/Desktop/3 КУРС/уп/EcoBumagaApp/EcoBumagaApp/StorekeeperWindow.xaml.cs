using EcoBumagaApp.Models;
using System.Windows;

namespace EcoBumagaApp
{
    public partial class StorekeeperWindow : Window
    {
        private readonly User _currentUser;

        //конструктор окна кладовщика
        public StorekeeperWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeWindow();          // сразу задаём заголовок и имя сотрудника
        }

        //устанавливает заголовок окна и отображаемое имя кладовщика
        private void InitializeWindow()
        {
            Title = $"Кладовщик: {_currentUser.FirstName} {_currentUser.LastName}";
            txtStorekeeperName.Text = $"{_currentUser.LastName} {_currentUser.FirstName}";
        }

        //обработчик нажатия кнопки "Выйти"
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            TryLogout();
        }

        //метод выхода пользователя из системы
        private void TryLogout()
        {
            if (!AskUserToConfirmLogout()) return;

            OpenLoginAndCloseThisWindow();
        }


        //подтверждение выхода пользователя
        private bool AskUserToConfirmLogout()
        {
            var result = MessageBox.Show(
                "Завершить смену кладовщика?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }

        //возврат к окну авторизации
        private void OpenLoginAndCloseThisWindow()
        {
            new LoginWindow().Show();
            Close();
        }
    }
}