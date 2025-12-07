using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using Unik1.MVVM.Models;

namespace Unik1.MVVM.View
{
    /// <summary>
    /// Логика взаимодействия для AddAuthUser.xaml
    /// </summary>
    public partial class AddAuthUser : Page
    {
        public bool RegistrationCompleted { get; private set; } = false;
        private AuthorizationUser _currentUser = new AuthorizationUser();
        public AddAuthUser(AuthorizationUser selectedUser)
        {
            InitializeComponent();
            if (selectedUser != null)
                _currentUser = selectedUser;
            DataContext = _currentUser;
            CmbROle.ItemsSource = unik1Entities.GetContext().Roles.Where(p => p.role_Id == 2).ToList(); 
        }
        private StringBuilder CheckFilds()
        {
            StringBuilder builder = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_currentUser.login))
                builder.AppendLine("Логин не валидный!");
            if (_currentUser.password == null)
                builder.AppendLine("Пароль не валидный!");
           
            return builder;
        }
        private void BtnAuthUser_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder _error = CheckFilds();
            if (_error.Length > 0)
            {
                MessageBox.Show(_error.ToString());
                return;
            }
            StringBuilder _passeror = new StringBuilder();
            if(_passeror.Length>0)
            {
                MessageBox.Show(_error.ToString());
                return;
            }
            if (_currentUser.auth_id == 0)
            {
                unik1Entities.GetContext().AuthorizationUser.Add(_currentUser);
            }
            try
            {
                unik1Entities.GetContext().SaveChanges();
                MessageBox.Show("Great");
                NavigationService.Refresh();
                Manager.CurrentUser = _currentUser;
                NavigationService.Navigate(new Registration((sender as Button).DataContext as Teachers, DataContext as AuthorizationUser));
                RegistrationCompleted = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void TbAuthId_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidatePassword();
        }
        private bool ValidatePassword()
        {
            string password = TbAuthId.Password;

            // Проверка длины (≥ 8 символов)
            if (password.Length < 8)
            {
                ValidationMessage.Text = "Пароль должен содержать не менее 8 символов.";
                BtnAuthUser.IsEnabled = false;
                return false;
            }

            // Проверка наличия заглавной буквы [A-Z]
            if (!Regex.IsMatch(password, "[A-Z]"))
            {
                ValidationMessage.Text = "Пароль должен содержать хотя бы одну заглавную букву (A-Z).";
                BtnAuthUser.IsEnabled = false;
                return false;
            }

            // Проверка наличия строчной буквы [a-z]
            if (!Regex.IsMatch(password, "[a-z]"))
            {
                ValidationMessage.Text = "Пароль должен содержать хотя бы одну строчную букву (a-z).";
                BtnAuthUser.IsEnabled = false;
                return false;
            }

            // Проверка наличия цифры [0-9]
            if (!Regex.IsMatch(password, "[0-9]"))
            {
                ValidationMessage.Text = "Пароль должен содержать хотя бы одну цифру (0-9).";
                BtnAuthUser.IsEnabled = false;
                return false;
            }

            // Проверка наличия метасимвола (специального символа)
            // Метасимволы: !@#$%^&*()_+-=[]{}|;:',.<>/?
            if (!Regex.IsMatch(password, "[!@#$%^&*()_+\\-=\\[\\]{}|;:'\",.<>/?]"))
            {
                ValidationMessage.Text = "Пароль должен содержать хотя бы один специальный символ (!@#$%^&* и др.).";
                BtnAuthUser.IsEnabled = false;
                return false;
            }

            // Если все проверки пройдены
            ValidationMessage.Text = "Пароль соответствует требованиям!";
            ValidationMessage.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
            BtnAuthUser.IsEnabled = true;
            _currentUser.password = TbAuthId.Password;
            return true;
        }

        // Обработчик кнопки подтверждения
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Пароль принят!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
