using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Unik1.MVVM.Models
{
    internal class Manager
    {
        public static Frame MainFrame {  get; set; }
        public static AuthorizationUser CurrentUser { get; set; }

    }
}
