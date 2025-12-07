using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для LoadAdd.xaml
    /// </summary>
    public partial class LoadAdd : Page
    {
        private MVVM.Models.Load _current = new MVVM.Models.Load();
        public LoadAdd(Models.Load selected)
        {
            InitializeComponent();
            if (selected != null)
            {
                _current = selected;
            }
            DataContext = _current;
            TbFio.ItemsSource = unik1Entities.GetContext().Teachers.ToList();
            Tbpredmet.ItemsSource = unik1Entities.GetContext().Predmet.ToList();
        }

        private void BtOK_Click(object sender, RoutedEventArgs e)
        {
            if (_current.load_id == 0)
            {
                unik1Entities.GetContext().Load.Add(_current);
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
