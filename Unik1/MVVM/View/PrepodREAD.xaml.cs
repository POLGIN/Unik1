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
    /// Логика взаимодействия для PrepodREAD.xaml
    /// </summary>
    public partial class PrepodREAD : Page
    {
        public PrepodREAD()
        {
            InitializeComponent();
            LBPrepods.ItemsSource = unik1Entities.GetContext().Teachers.ToList();
        }
    }
}
