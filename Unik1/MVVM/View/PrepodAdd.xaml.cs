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
    /// Логика взаимодействия для PrepodAdd.xaml
    /// </summary>
    public partial class PrepodAdd : Page
    {
        private Models.Teachers _current = new Models.Teachers();
        public PrepodAdd(Teachers selected)
        {
            InitializeComponent();
            if (selected != null)
            {
                _current = selected;
            }
            DataContext = _current;
            TbСat.ItemsSource = unik1Entities.GetContext().Categories.ToList();
        }

        private void BtOK_Click(object sender, RoutedEventArgs e)
        {
            if (_current.teacher_id == 0)
            {
                unik1Entities.GetContext().Teachers.Add(_current);
            }
            try
            {
                unik1Entities.GetContext().SaveChanges();
                MessageBox.Show("Успех!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
