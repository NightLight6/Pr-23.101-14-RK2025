using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Pr_23._101_14_RK2025.Entity;

namespace Pr_23._101_filippov_3
{
    public partial class MainWindow : Window
    {
        private Entities _dbContext;

        public MainWindow()
        {
            InitializeComponent();
            InitializeDbContext();
            LoadAllTeachers();
        }

        private void InitializeDbContext()
        {
            try
            {
                _dbContext = new Entities();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllTeachers()
        {
            try
            {
                var teachers = _dbContext.Teachers.ToList();
                LoadData.ItemsSource = teachers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить данные: {ex.Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = TxtSearchLastName.Text.Trim();
                string sortTag = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                var query = _dbContext.Teachers.AsQueryable();

                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(t => t.LastName.Contains(searchText));
                }

                IQueryable<Teachers> sortedQuery;
                if (sortTag == "FirstNameDesc")
                {
                    sortedQuery = query.OrderByDescending(t => t.FirstName);
                }
                else if (sortTag == "SpecialityAsc")
                {
                    sortedQuery = query.OrderBy(t => t.Speciality != null ? t.Speciality.Title : string.Empty);
                }
                else
                {
                    sortedQuery = query;
                }

                var searchResults = sortedQuery.ToList();

                if (searchResults.Count == 0)
                {
                    MessageBox.Show("Результаты поиска отсутствуют.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LoadData.ItemsSource = searchResults;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при поиске: {ex.Message}", "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}