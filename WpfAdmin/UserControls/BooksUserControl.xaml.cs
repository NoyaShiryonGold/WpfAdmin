using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfAdmin.AdminServiceReference;
using WpfAdmin.Windows;

namespace WpfAdmin.UserControls
{
    /// <summary>
    /// Interaction logic for BooksUserControl.xaml
    /// </summary>
    public partial class BooksUserControl : UserControl
    {
        private AdminServiceClient serviceClient;
        private BooksList allBooks;
        private ReadingList readings;
        private int readers;
        public BooksUserControl()
        {
            InitializeComponent();
            serviceClient = new AdminServiceClient();

            ComboBoxWriters.ItemsSource = serviceClient.GetWriters();
            ComboBoxWriters.DisplayMemberPath = "Name";
            ComboBoxGenres.ItemsSource = serviceClient.GetGenres();
            ComboBoxGenres.DisplayMemberPath = "Name";

            ListBoxBooks.ItemsSource = allBooks = serviceClient.GetBooks();
            readers = serviceClient.GetUsers().Count;
            ListBoxBooks.SelectedIndex = 0;
        }

        private void ListBoxBooks_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Book book = ListBoxBooks.SelectedItem as Book;
            if (book != null)
            {
                MainPanel.DataContext = book;
                LoadBookStatistics(book);
            }
        }
        private void LoadBookStatistics(Book book)
        {
            readings = serviceClient.GetReadingByBook(book);

            int finished = readings.Count(r => r.Finished);
            int wantToRead = readings.Count(r => r.WantToRead);
            int totalUsers = readers;


            BuildRatingChart();
            BuildStackedReadersChart(finished, wantToRead, totalUsers);
        }

        private void BuildRatingChart()
        {
            RatingChart.Series = new SeriesCollection();
            RatingChart.ToolTip = null;
            // פלטת הצבעים היוקרתית
            var colors = new[] { "#5D4037", "#8D6E63", "#C89B7B", "#D4AF37", "#E2D1C3" };

            for (int i = 1; i <= 5; i++)
            {
                int count = readings.Count(r => r.Rate == i);

                RatingChart.Series.Add(new RowSeries
                {
                    Title = $"Rate {i}",
                    Values = new ChartValues<int> { count },
                    Fill = (SolidColorBrush)new BrushConverter().ConvertFromString(colors[i - 1]),
                    ToolTip = null,
                    DataLabels = true,
                    LabelPoint = p => $"{p.X} users",
                    LabelsPosition = BarLabelPosition.Top,
                    Foreground = Brushes.White,
                    FontSize = 18,
                    MaxRowHeigth = 35,
                    RowPadding = 5
                });
            }
            if (readings.Count > 0)
                AverageRatingGauge.Value = Math.Round(readings.Where(r => r.Rate > 0).Average(r => r.Rate), 1);
        }

        private void BuildStackedReadersChart(int finished, int wantToRead, int totalUsers)
        {
            ReadersChart.Series = new SeriesCollection();

            // חישוב אחוזים למטרת התצוגה בתווית
            double finishedPct = totalUsers > 0 ? (double)finished / totalUsers : 0;
            double wantToReadPct = totalUsers > 0 ? (double)wantToRead / totalUsers : 0;

            // טבעת חיצונית - סיימו לקרוא
            ReadersChart.Series.Add(new PieSeries
            {
                Title = "Finished",
                Values = new ChartValues<double> { finished },
                Fill = (SolidColorBrush)new BrushConverter().ConvertFromString("#D4AF37"),
                DataLabels = true,
                LabelPoint = p => $"{finishedPct:P0}",
                FontSize = 14,
                PushOut = 5
            });

            // טבעת פנימית - מעוניינים לקרוא
            ReadersChart.Series.Add(new PieSeries
            {
                Title = "Want to Read",
                Values = new ChartValues<double> { wantToRead },
                Fill = new SolidColorBrush(Color.FromRgb(200, 155, 123)),
                DataLabels = true,
                LabelPoint = p => $"{wantToReadPct:P0}",
                FontSize = 14
            });


            // השלמה ל-100% כדי ליצור את המראה של ה-Gauge
            double remaining = totalUsers - (finished + wantToRead);
            if (remaining > 0)
            {
                ReadersChart.Series.Add(new PieSeries
                {
                    Title = "",
                    Values = new ChartValues<double> { remaining },
                    Fill = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)), // צבע רקע עמום
                    DataLabels = false,
                    IsHitTestVisible = false
                });
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            BookEditWindow editWindow = new BookEditWindow(null);
            editWindow.ShowDialog();
            if ((bool)editWindow.DialogResult)
                ListBoxBooks.ItemsSource = allBooks = serviceClient.GetBooks();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (ListBoxBooks.SelectedItem is Book book)
            {
                BookEditWindow newWindow = new BookEditWindow(book);
                newWindow.ShowDialog();
                if ((bool)newWindow.DialogResult)
                    ListBoxBooks.ItemsSource = allBooks = serviceClient.GetBooks();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ListBoxBooks.SelectedItem is Book book)
            {
                if (MessageBox.Show($"Delete {book.Title}, by {book.Writer.Name}?", "Delete!", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    if (serviceClient.DeleteBook(book))
                    {
                        ListBoxBooks.ItemsSource = allBooks = serviceClient.GetBooks();
                    }
                }
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxWriters.SelectedItem == null)
            {
                RefreshBookList();
            }
            else
            {
                ApplyFilters();
            }
        }
        private void RefreshBookList()
        {
            ListBoxBooks.ItemsSource = allBooks;
        }


        private void ApplyFilters()
        {
            List<Book> filtered = null;

            if (ComboBoxWriters.SelectedItem != null && ComboBoxGenres.SelectedItem == null)
            {
                Writer selectedWriter = ComboBoxWriters.SelectedItem as Writer;
                filtered = allBooks.FindAll(b => b.Writer.ID == selectedWriter.ID);
            }
            else if (ComboBoxWriters.SelectedItem == null && ComboBoxGenres.SelectedItem != null)
            {
                Genre selectedGenre = ComboBoxGenres.SelectedItem as Genre;
                filtered = allBooks.FindAll(b => b.Genre.ID == selectedGenre.ID);
            }
            else
            {
                Writer selectedWriter = ComboBoxWriters.SelectedItem as Writer;
                Genre selectedGenre = ComboBoxGenres.SelectedItem as Genre;
                filtered = allBooks.FindAll(b => b.Genre.ID == selectedGenre.ID && b.Writer.ID == selectedWriter.ID);
            }

            ListBoxBooks.ItemsSource = filtered;
        }
    }
}
