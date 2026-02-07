using EcoBumagaApp.Models;
using System.Windows;

namespace EcoBumagaApp
{
    public partial class ReceiverWindow : Window
    {
        private readonly User _currentUser;

        //конструктор окна приёмщика
        public ReceiverWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeWindow();          // сразу настраиваем внешний вид окна
        }

        //настраивает заголовок окна и отображаемое имя приёмщика
        private void InitializeWindow()
        {
            Title = $"Приёмщик: {_currentUser.FirstName} {_currentUser.LastName}";
            txtReceiverName.Text = $"{_currentUser.LastName} {_currentUser.FirstName}";
        }

        //обработка нажатия кнопки выхода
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

        private bool AskUserToConfirmLogout()
        {
            var result = MessageBox.Show(
                "Завершить смену и выйти?",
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