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
using Unik1.MVVM.Models;
using Unik1.Windows;

namespace Unik1.MVVM.View
{
    /// <summary>
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Page
    {
        public bool RegistrationCompleted { get; private set; } = false;
        private Teachers teach = new Teachers();
        public Registration(Teachers selectedTeach, AuthorizationUser authi)
        {
            InitializeComponent();
            if (selectedTeach != null)
                teach = selectedTeach;
            DataContext = teach;
            teach.auth_Id = Manager.CurrentUser.auth_id;
            TbСat.ItemsSource = unik1Entities.GetContext().Categories.ToList();

        }
        private StringBuilder CheckFilds()
        {
            StringBuilder builder = new StringBuilder();
            if (string.IsNullOrWhiteSpace(teach.fio))
                builder.AppendLine("Логин не валидный!");
            if (teach.apart == 0)
                builder.AppendLine("Пароль не валидный!");
            if (string.IsNullOrWhiteSpace(teach.house))
                builder.AppendLine("Пароль не валидный!");
            if (string.IsNullOrWhiteSpace(teach.str))
                builder.AppendLine("Пароль не валидный!");
            if(teach.auth_Id != Manager.CurrentUser.auth_id)
                builder.AppendLine("2");
            return builder;
        }

        private void BtBack_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void BtOK_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder _error = CheckFilds();
            if (_error.Length > 0)
            {
                MessageBox.Show(_error.ToString());
                return;
            }
            if (teach.teacher_id == 0)
            {
                unik1Entities.GetContext().Teachers.Add(teach);
            }
            try
            {
                unik1Entities.GetContext().SaveChanges();
                MessageBox.Show("Great");
                NavigationService.Refresh();
                RegistrationCompleted = true;
                StartWindow startWindow = new StartWindow();
                startWindow.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
