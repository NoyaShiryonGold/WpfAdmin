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
using WpfAdmin.UserControls;

namespace WpfAdmin.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Dashboard_Click(object sender, RoutedEventArgs e) { NavigateTo(new DashboardUserControl()); }
        private void Books_Click(object sender, RoutedEventArgs e) { NavigateTo(new BooksUserControl()); }
        private void Users_Click(object sender, RoutedEventArgs e) { NavigateTo(new UsersUserControl()); }
        private void Data_Click(object sender, RoutedEventArgs e) { NavigateTo(new DataUserControl()); }

        private void NavigateTo(UserControl userControl)
        {
            GridMain.Children.Clear();
            GridMain.Children.Add(userControl);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}
