using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class ProductionBatchEditWindow : Window
    {
        private ProductionBatch _batch;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public ProductionBatchEditWindow(ProductionBatch batch, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = batch == null;
            if (_isNew)
                _batch = new ProductionBatch();
            else
                _batch = batch;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            cmbRecipe.ItemsSource = _context.CheeseRecipes.ToList();
            cmbCheesemaker.ItemsSource = _context.Employees.Where(e => e.RoleId == 3).ToList();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление партии" : "Редактирование партии";
            if (!_isNew)
            {
                cmbRecipe.SelectedValue = _batch.RecipeId;
                cmbCheesemaker.SelectedValue = _batch.ResponsibleCheesemakerId;
                dpStartDate.SelectedDate = _batch.StartDate;
                txtOutputQuantity.Text = _batch.OutputQuantity?.ToString();
                dpEndDate.SelectedDate = _batch.EndDate;
                if (_batch.Status != null)
                    cmbStatus.Text = _batch.Status;
                txtNotes.Text = _batch.ComplianceNotes;
            }
            else
            {
                dpStartDate.SelectedDate = DateTime.Now;
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void DisableFields()
        {
            cmbRecipe.IsEnabled = false;
            cmbCheesemaker.IsEnabled = false;
            dpStartDate.IsEnabled = false;
            txtOutputQuantity.IsEnabled = false;
            dpEndDate.IsEnabled = false;
            cmbStatus.IsEnabled = false;
            txtNotes.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // 1. Обязательные поля
            if (cmbRecipe.SelectedValue == null)
            {
                MessageBox.Show("Выберите рецепт (тип сыра)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbRecipe.Focus();
                return;
            }
            if (cmbCheesemaker.SelectedValue == null)
            {
                MessageBox.Show("Выберите ответственного сыродела", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbCheesemaker.Focus();
                return;
            }
            if (!dpStartDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату начала производства", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpStartDate.Focus();
                return;
            }

            // 2. Проверка количества на выходе (если заполнено)
            if (!string.IsNullOrWhiteSpace(txtOutputQuantity.Text))
            {
                if (!decimal.TryParse(txtOutputQuantity.Text, out decimal quantity) || quantity <= 0)
                {
                    MessageBox.Show("Количество на выходе должно быть положительным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtOutputQuantity.Focus();
                    return;
                }
            }

            // 3. Проверка даты окончания (если заполнена)
            if (dpEndDate.SelectedDate.HasValue && dpEndDate.SelectedDate.Value < dpStartDate.SelectedDate.Value)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpEndDate.Focus();
                return;
            }

            // 4. Статус должен быть выбран
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус партии", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbStatus.Focus();
                return;
            }

            // Сохранение (остальной код)
            _batch.RecipeId = (int)cmbRecipe.SelectedValue;
            _batch.ResponsibleCheesemakerId = (int)cmbCheesemaker.SelectedValue;
            _batch.StartDate = dpStartDate.SelectedDate ?? DateTime.Now;
            if (!string.IsNullOrWhiteSpace(txtOutputQuantity.Text))
                _batch.OutputQuantity = decimal.Parse(txtOutputQuantity.Text);
            else
                _batch.OutputQuantity = null;
            _batch.EndDate = dpEndDate.SelectedDate;
            _batch.Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            _batch.ComplianceNotes = txtNotes.Text;

            if (_isNew)
                _context.ProductionBatches.Add(_batch);
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}