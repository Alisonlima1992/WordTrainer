using System;
using System.Collections.Generic;
using System.Windows;

namespace WordTrainer
{
    public partial class AddWordWindow : Window
    {
        public CWord? CreatedWord { get; private set; }

        public AddWordWindow(List<string> categories, string? currentCategory)
        {
            InitializeComponent();
            CategoryBox.ItemsSource = categories;
            CategoryBox.Text = currentCategory ?? "";
            ForeignBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CreatedWord = new CWord(ForeignBox.Text, TranslationBox.Text, CategoryBox.Text);
                DialogResult = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
