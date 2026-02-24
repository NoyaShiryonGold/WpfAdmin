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
using WpfAdmin.AdminServiceReference;
using WpfAdmin.Windows;

namespace WpfAdmin
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly AdminServiceClient adminService;
        public LoginWindow()
        {
            InitializeComponent();
            adminService = new AdminServiceClient();
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow a = new MainWindow();
            a.Show();
            this.Close();
            TextBlockError.Text =string.Empty;
            string username = TextBoxUsername.Text;
            string password = PasswordBox.Password;
            if (IsValidUsername(username) && IsValidPassword(password))
            {
                User user = adminService.Login(username, password);
                if (user == null)
                {
                    TextBlockError.Text = "Username or password do not much service data";
                    return;
                }
                if (!user.IsAdmin)
                {
                    TextBlockError.Text = "User NOT amdin!";
                    return;
                }
                if (user != null && user.IsAdmin)
                {
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
            }
            else
            {
                TextBlockError.Text = "Invalid username or password";
            }
        }
        private bool IsValidUsername(string username)
        {
            // Basic rules: not empty, min length, no spaces
            if (string.IsNullOrWhiteSpace(username)) return false;
            if (username.Length < 3) return false;
            if (username.Contains(" ")) return false;

            return true;
        }

        private bool IsValidPassword(string password)
        {
            // Basic rules: not empty, min length
            if (string.IsNullOrWhiteSpace(password)) return false;
            if (password.Length < 6) return false;

            return true;
        }
    }
}
