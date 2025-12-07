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

namespace Unik1.MVVM.View
{
    /// <summary>
    /// Логика взаимодействия для Load.xaml
    /// </summary>
    public partial class Load : Page
    {
        public Load()
        {
            InitializeComponent();
            LVLoad.ItemsSource = unik1Entities.GetContext().Load.OrderBy(p => p.load_id).ToList();
        }

        private void BtEdit_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new LoadEdit((sender as Button).DataContext as MVVM.Models.Load));
        }

        private void BtDel_Click(object sender, RoutedEventArgs e)
        {
            var selected = LVLoad.SelectedItems.Cast<Models.Load>().ToList();
            MessageBoxResult messageBoxResult = MessageBox.Show($"Удалить запись?", "Удаление", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (messageBoxResult == MessageBoxResult.OK)
            {
                try
                {
                    Models.Load x = selected[0];
                    unik1Entities.GetContext().Load.Remove(x);
                    unik1Entities.GetContext().SaveChanges();
                    MessageBox.Show("Запись сохранена!");
                    List<Models.Load> loads = unik1Entities.GetContext().Load.OrderBy(p => p.load_id).ToList();
                    LVLoad.ItemsSource = loads;
                    LVLoad.ItemsSource = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtAdd_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new MVVM.View.LoadAdd((sender as Button).DataContext as Models.Load));
        }
    }
}
