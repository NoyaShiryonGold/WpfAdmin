using LiveCharts;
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
using MaterialDesignThemes;
using MaterialDesignThemes.Wpf;

namespace WpfAdmin.UserControls
{
    /// <summary>
    /// Interaction logic for UsersUserControl.xaml
    /// </summary>
    public partial class UsersUserControl : UserControl
    {
        private AdminServiceClient ServiceClient;
        private UserList allUsers;
        private ReadingList userReading;
        public UsersUserControl()
        {
            InitializeComponent();
            ServiceClient = new AdminServiceClient();
            allUsers = ServiceClient.GetUsers();
            ListBoxUsers.ItemsSource = allUsers;
            UpdateAdminRatio();
        }

        private void ListBoxUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListBoxUsers.SelectedItem is User selectedUser)
            {
                UserDetailsPanel.DataContext = selectedUser;

                int age = DateTime.Today.Year - selectedUser.Bday.Year;
                if (selectedUser.Bday.Date > DateTime.Today.AddYears(-age)) age--;
                TextBlockAge.Text = $"({age} years old)";
                selectedUser.Finished = ServiceClient.GetBooksFinished(selectedUser);
                selectedUser.WishList = ServiceClient.GetBooksWishList(selectedUser);
                double totalBooks = selectedUser.Finished.Count + selectedUser.WishList.Count;
                if (totalBooks > 0)
                {
                    UpdateGenreStats(selectedUser);
                }
                else
                {
                   // ActivityGauge.Value = 0;
                }

                var topGenres = selectedUser.Finished
                    .GroupBy(b => b.Genre.Name)
                    .Select(g => g.Key)
                    .ToList();

                //ListBoxFavoriteGenres.ItemsSource = topGenres;
            }
        }

        private void UpdateAdminRatio()
        {
            if (allUsers != null && allUsers.Count > 0)
            {
                double adminCount = allUsers.Count(u => u.IsAdmin);
                AdminRatioGauge.Value = Math.Round((adminCount / allUsers.Count) * 100, 1);
            }
        }


        private void TextBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            List<User> filtered = null;

            if (!string.IsNullOrWhiteSpace(TextBoxSearch.Text) && !(bool)CheckBoxAdminsOnly.IsChecked)
            {
                filtered = filtered.FindAll(u => u.Email.ToLower().Contains(TextBoxSearch.Text.ToLower()));
            }

            else if ((bool)CheckBoxAdminsOnly.IsChecked && string.IsNullOrWhiteSpace(TextBoxSearch.Text))
            {
                filtered = filtered.FindAll(u => u.IsAdmin);
            }
            else
            {
                filtered = filtered.FindAll(u => u.IsAdmin && u.Email.ToLower().Contains(TextBoxSearch.Text.ToLower()));
            }

            ListBoxUsers.ItemsSource = filtered.ToList();
        }


        private void ToggleAdmin_Click(object sender, RoutedEventArgs e)
        {
            if (ListBoxUsers.SelectedItem is User selectedUser)
            {
                selectedUser.IsAdmin = !selectedUser.IsAdmin;
                ServiceClient.UpdateUser(selectedUser);
                MessageBox.Show($"{selectedUser.Username} is now {(selectedUser.IsAdmin ? "an Admin" : "a Regular User")}");
                UpdateAdminRatio();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ListBoxUsers.SelectedItem is User selectedUser)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete {selectedUser.Username}?", "Confirm", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    ServiceClient.DeleteUser(selectedUser);
                }
            }
        }
        private void EditUser_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (ListBoxUsers.SelectedItem is User selectedUser)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to Reset {selectedUser.Username} password?", "Confirm", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    selectedUser.Password = "1234ABcd#";
                    ServiceClient.DeleteUser(selectedUser);
                }
            }
        }
        private void UpdateGenreStats(User user)
        {
            // קריאה לשירות לקבלת רשימת הקריאה (ReadingList)
            userReading = ServiceClient.GetReadingListByUser(user);

            if (userReading == null || !userReading.Any())
            {
                RowSeriesGenres.Values = new ChartValues<int>();
                ItemsControlAllGenres.ItemsSource = null;
                return;
            }

            var genreStats = userReading
                .GroupBy(r => r.Book.Genre.Name)
                .Select(g => new {
                    Name = g.Key,
                    Count = g.Count(),
                    // חישוב ממוצע רק לספרים שדורגו (גדול מ-0)
                    AvgRating = g.Any(r => r.Rate > 0) ? g.Where(r => r.Rate > 0).Average(r => (double)r.Rate) : 0
                })
                .OrderBy(g => g.Count)
                .ToList();

            // עדכון הגרף (Top 5)
            var top5 = genreStats.Take(5).ToList();

            // הצבת הערכים ישירות לאלמנטים שנתנו להם שם ב-XAML
            RowSeriesGenres.Values = new ChartValues<int>(top5.Select(g => g.Count));
            AxisYGenres.Labels = top5.Select(g => $"{g.Name} ({g.AvgRating:F1}★)").ToList();

            // עדכון ה-Chips
            ItemsControlAllGenres.ItemsSource = genreStats.OrderByDescending(g=>g.Count);
        }

        private void GenreChip_Click(object sender, RoutedEventArgs e)
        {
            var chip = sender as Chip;
            // חילוץ שם הז'אנר מה-Chip (הנתונים שנשלחו ל-ItemsSource שלו)
            dynamic genreData = chip.DataContext;
            string selectedGenre = genreData.Name;

            // הצגת הכותרת ועדכון הטקסט
            TextBlockSelectedGenre.Text = $"Books in {selectedGenre}:";
            TextBlockSelectedGenre.Visibility = Visibility.Visible;

            // סינון הרשימה המלאה של המשתמש לפי הז'אנר שנבחר
            if (userReading != null)
            {
                var filteredBooks = userReading
                    .Where(r => r.Book.Genre.Name == selectedGenre)
                    .OrderByDescending(r => r.Finished) // קודם אלו שסיים
                    .ToList();

                ItemsControlGenreBooks.ItemsSource = filteredBooks;
            }
        }

        private void ShowBooksByGenre(string genre, List<Book> finished, List<Book> wishList)
        {
            // לדוגמה: יצירת הודעה מעוצבת או פתיחת פופ-אפ
            string message = $"Books in {genre}:\n\n";
            message += "✅ FINISHED:\n" + string.Join("\n", finished.Select(b => "- " + b.Title));
            message += "\n\n⏳ WISH LIST:\n" + string.Join("\n", wishList.Select(b => "- " + b.Title));

            MessageBox.Show(message, $"User Reading Profile: {genre}");
        }
    }
}