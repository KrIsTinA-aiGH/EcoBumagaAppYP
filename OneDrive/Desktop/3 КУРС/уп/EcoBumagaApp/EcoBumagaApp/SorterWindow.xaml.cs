using EcoBumagaApp.Models;
using System.Windows;

namespace EcoBumagaApp
{
    public partial class SorterWindow : Window
    {
        private readonly User _currentUser;

        // конструктор окна сортировщика
        public SorterWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeWindow();          // сразу задаём заголовок и имя
        }

        //устанавливает заголовок окна и отображаемое имя сортировщика
        private void InitializeWindow()
        {
            Title = $"Сортировщик: {_currentUser.FirstName} {_currentUser.LastName}";
            txtSorterName.Text = $"{_currentUser.LastName} {_currentUser.FirstName}";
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

        private bool AskUserToConfirmLogout()
        {
            var result = MessageBox.Show(
                "Завершить смену сортировщика?",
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