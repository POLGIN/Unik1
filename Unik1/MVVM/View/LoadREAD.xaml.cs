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
    /// Логика взаимодействия для LoadREAD.xaml
    /// </summary>
    public partial class LoadREAD : Page
    {
        public LoadREAD()
        {
            InitializeComponent();
            LVLoad.ItemsSource = unik1Entities.GetContext().Load.ToList();
        }
    }
}
