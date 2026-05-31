using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class MilkBatchEditWindow : Window
    {
        private MilkBatch _batch;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public MilkBatchEditWindow(MilkBatch batch, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = batch == null;
            if (_isNew)
                _batch = new MilkBatch();
            else
                _batch = batch;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            cmbSourceAnimal.ItemsSource = _context.Animals.ToList();
            cmbResponsible.ItemsSource = _context.Employees.ToList();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление партии молока" : "Редактирование партии молока";
            if (!_isNew)
            {
                dpReceiptDate.SelectedDate = _batch.ReceiptDate;
                cmbSourceType.Text = _batch.SourceType;
                if (_batch.SourceAnimalId.HasValue) cmbSourceAnimal.SelectedValue = _batch.SourceAnimalId;
                cmbResponsible.SelectedValue = _batch.ResponsibleEmployeeId;
                txtTemperature.Text = _batch.Temperature.ToString();
                txtFat.Text = _batch.FatContent.ToString();
                txtProtein.Text = _batch.ProteinContent.ToString();
                cmbStatus.Text = _batch.Status;
                txtNotes.Text = _batch.Notes;
            }
            else
            {
                dpReceiptDate.SelectedDate = DateTime.Now;
                cmbSourceType.SelectedIndex = 0;
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void DisableFields()
        {
            dpReceiptDate.IsEnabled = false;
            cmbSourceType.IsEnabled = false;
            cmbSourceAnimal.IsEnabled = false;
            cmbResponsible.IsEnabled = false;
            txtTemperature.IsEnabled = false;
            txtFat.IsEnabled = false;
            txtProtein.IsEnabled = false;
            cmbStatus.IsEnabled = false;
            txtNotes.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // 1. Обязательные поля
            if (!dpReceiptDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату приёма молока", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpReceiptDate.Focus();
                return;
            }
            if (cmbSourceType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип источника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbSourceType.Focus();
                return;
            }
            if (cmbResponsible.SelectedValue == null)
            {
                MessageBox.Show("Выберите ответственного сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbResponsible.Focus();
                return;
            }

            // 2. Проверка числовых полей
            if (!decimal.TryParse(txtTemperature.Text, out decimal temp) || temp < -5 || temp > 50)
            {
                MessageBox.Show("Температура должна быть числом от -5 до 50 °C", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTemperature.Focus();
                return;
            }
            if (!decimal.TryParse(txtFat.Text, out decimal fat) || fat < 0 || fat > 100)
            {
                MessageBox.Show("Жирность должна быть числом от 0 до 100 %", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFat.Focus();
                return;
            }
            if (!decimal.TryParse(txtProtein.Text, out decimal protein) || protein < 0 || protein > 100)
            {
                MessageBox.Show("Содержание белка должно быть числом от 0 до 100 %", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProtein.Focus();
                return;
            }

            // 3. Если источник "От животного", нужно выбрать животное
            string sourceType = (cmbSourceType.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (sourceType == "От животного" && cmbSourceAnimal.SelectedValue == null)
            {
                MessageBox.Show("При типе 'От животного' необходимо выбрать конкретное животное", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbSourceAnimal.Focus();
                return;
            }

            // 4. Статус
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус партии", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbStatus.Focus();
                return;
            }

        _batch.ReceiptDate = dpReceiptDate.SelectedDate ?? DateTime.Now;
            _batch.SourceType = (cmbSourceType.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (cmbSourceAnimal.SelectedValue != null)
                _batch.SourceAnimalId = (int)cmbSourceAnimal.SelectedValue;
            else
                _batch.SourceAnimalId = null;
            _batch.ResponsibleEmployeeId = (int)cmbResponsible.SelectedValue;
            _batch.Temperature = decimal.Parse(txtTemperature.Text);
            _batch.FatContent = decimal.Parse(txtFat.Text);
            _batch.ProteinContent = decimal.Parse(txtProtein.Text);
            _batch.Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            _batch.Notes = txtNotes.Text;

            if (_isNew)
                _context.MilkBatches.Add(_batch);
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