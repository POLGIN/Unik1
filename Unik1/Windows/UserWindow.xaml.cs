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

namespace Unik1.Windows
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        public UserWindow()
        {
            InitializeComponent();
        }

        private void BtLoad_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new MVVM.View.LoadREAD());
        }

        private void BtPrepod_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new MVVM.View.PrepodREAD());
        }

        private void BtBack_Click(object sender, RoutedEventArgs e)
        {
            StartWindow startWindow = new StartWindow();
            startWindow.Show();
            this.Close();
        }
    }
}
