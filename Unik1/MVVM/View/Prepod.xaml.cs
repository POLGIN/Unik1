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
    /// Логика взаимодействия для Prepod.xaml
    /// </summary>
    public partial class Prepod : Page
    {
        public Prepod()
        {
            InitializeComponent();
            LBPrepods.ItemsSource = unik1Entities.GetContext().Teachers.OrderBy(p => p.teacher_id).ToList();
        }

        private void BtEdit_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new PrepodEdit((sender as Button).DataContext as Models.Teachers));
        }

        private void BtDel_Click(object sender, RoutedEventArgs e)
        {
            var selected = LBPrepods.SelectedItems.Cast<Models.Teachers>().ToList();
            MessageBoxResult messageBoxResult = MessageBox.Show($"Удалить запись?", "Удаление", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (messageBoxResult == MessageBoxResult.OK)
            {
                try
                {
                    Models.Teachers x = selected[0];
                    unik1Entities.GetContext().Teachers.Remove(x);
                    unik1Entities.GetContext().SaveChanges();
                    MessageBox.Show("Запись сохранена!");
                    List<Models.Teachers> prepods = unik1Entities.GetContext().Teachers.OrderBy(p => p.teacher_id).ToList();
                    LBPrepods.ItemsSource = prepods;
                    LBPrepods.ItemsSource = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtAdd_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new MVVM.View.PrepodAdd((sender as Button).DataContext as Teachers));
        }
    }
}
