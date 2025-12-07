using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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

namespace Unik1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtOK_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<AuthorizationUser> user = unik1Entities.GetContext().AuthorizationUser.ToList();
                AuthorizationUser users = user.FirstOrDefault(p => p.login == TbLogin.Text && p.password == TbPass.Text);
                if (users != null)
                {
                    switch (users.role_id)
                    {
                        case 1:
                            Manager.CurrentUser = users;
                            AdminWindow adminWindow = new AdminWindow();
                            adminWindow.Show();
                            this.Close();
                            break;

                        case 2:
                            Manager.CurrentUser = users;
                            UserWindow userWindow = new UserWindow();
                            userWindow.Show();
                            this.Close();
                            break;
                    }

                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void BtBack_Click(object sender, RoutedEventArgs e)
        {
            StartWindow startWindow = new StartWindow();
            startWindow.Show();
            this.Close();
        }
    }
}
