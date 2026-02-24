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
using WpfAdmin.AdminServiceReference;

namespace WpfAdmin.Windows
{
    public partial class BookEditWindow : Window
    {
        private Book CurrentBook;
        private AdminServiceClient serviceClient;

        public BookEditWindow(Book book)
        {
            InitializeComponent();
            serviceClient = new AdminServiceClient();
            cbWriter.ItemsSource = serviceClient.GetWriters();
            cbGenre.ItemsSource = serviceClient.GetGenres();

            if (book == null)
            {
                CurrentBook = new Book();
                Title = "New Book";
            }
            else
            {
                CurrentBook = book;
                Title = "Update Book";
                cbWriter.SelectedValue = CurrentBook.Writer.ID;
                cbGenre.SelectedValue = CurrentBook.Genre.ID;
            }

            this.DataContext = CurrentBook;
        }

        private void ShowError(string message)
        {
            lblError.Text = "⚠️ " + message;
            lblError.Visibility = Visibility.Visible;
        }

        private async void GenerateAI_Click(object sender, RoutedEventArgs e)
        {
            lblError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ShowError("Please enter a book title first.");
                return;
            }

            try
            {
                this.Cursor = Cursors.Wait;
                ((Button)sender).IsEnabled = false;

                string aiDescription = await Task.Run(() =>
                    serviceClient.GetAI_Description(CurrentBook));

                if (!string.IsNullOrEmpty(aiDescription))
                {
                    txtDesc.Text = aiDescription;
                    CurrentBook.Description = aiDescription;
                }
            }
            catch (Exception ex)
            {
                ShowError("AI Connection failed. Please try again.");
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
                ((Button)sender).IsEnabled = true;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            lblError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ShowError("Book title is required.");
                return;
            }

            if (cbWriter.SelectedItem == null || cbGenre.SelectedItem == null)
            {
                ShowError("Please select both a writer and a genre.");
                return;
            }
            if (CurrentBook.ID == 0)
            {
                CurrentBook.Genre = cbGenre.SelectedItem as Genre;
                CurrentBook.Writer = cbWriter.SelectedItem as Writer;
                serviceClient.AddBook(CurrentBook);
            }
            else
            {
                serviceClient.UpdateBook(CurrentBook);
            }
            DialogResult = true;
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
