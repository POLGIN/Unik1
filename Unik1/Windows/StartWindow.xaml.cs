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
using System.Windows.Shapes;
using Unik1.MVVM.Models;
using Unik1.MVVM.View;

namespace Unik1.Windows
{
    /// <summary>
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        public bool RegistrationCompleted { get; private set; } = false;
        public StartWindow()
        {
            InitializeComponent();
        }

        private void Bt_Auth_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Bt_Reg_Click(object sender, RoutedEventArgs e)
        {
            FrameMain.NavigationService.Navigate(new MVVM.View.AddAuthUser(null));
            
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(!RegistrationCompleted)
            {
                // Спрашиваем пользователя, уверен ли он
                var result = MessageBox.Show(
                    "Вы не завершили регистрацию. Хотите выйти?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true; // Отменяем закрытие
                    return;
                }
            }

            // Если регистрация завершена или пользователь подтвердил выход - закрываем
            e.Cancel = false;
        }
    }
}
