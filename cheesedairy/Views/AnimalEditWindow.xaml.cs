using System;
using System.Linq;
using System.Windows;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class AnimalEditWindow : Window
    {
        private Animal _animal;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public AnimalEditWindow(Animal animal, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = animal == null;
            if (_isNew)
                _animal = new Animal();
            else
                _animal = animal;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            var animals = _context.Animals.ToList();
            cmbMother.ItemsSource = animals;
            cmbFather.ItemsSource = animals;
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление животного" : "Редактирование животного";
            txtNumber.Text = _animal.AnimalNumber;
            txtBreed.Text = _animal.Breed;
            dpBirthDate.SelectedDate = _animal.BirthDate;
            if (_animal.MotherId.HasValue) cmbMother.SelectedValue = _animal.MotherId;
            if (_animal.FatherId.HasValue) cmbFather.SelectedValue = _animal.FatherId;
            txtCharacteristics.Text = _animal.BreedCharacteristics;
            txtHealth.Text = _animal.CurrentHealthStatus;
        }

        private void DisableFields()
        {
            txtNumber.IsEnabled = false;
            txtBreed.IsEnabled = false;
            dpBirthDate.IsEnabled = false;
            cmbMother.IsEnabled = false;
            cmbFather.IsEnabled = false;
            txtCharacteristics.IsEnabled = false;
            txtHealth.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Введите номер животного", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNumber.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBreed.Text) || System.Text.RegularExpressions.Regex.IsMatch(txtBreed.Text, @"\d"))
            {
                MessageBox.Show("Введите породу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBreed.Focus();
                return;
            }
            if (!dpBirthDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату рождения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpBirthDate.Focus();
                return;
            }
            if (dpBirthDate.SelectedDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpBirthDate.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHealth.Text))
            {
                MessageBox.Show("Введите состояние здоровья", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtHealth.Focus();
                return;
            }

            // Проверка, что животное не является родителем самого себя
            if (cmbMother.SelectedValue != null && (int)cmbMother.SelectedValue == (_isNew ? 0 : _animal.AnimalId))
            {
                MessageBox.Show("Животное не может быть своей матерью", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbMother.Focus();
                return;
            }
            if (cmbFather.SelectedValue != null && (int)cmbFather.SelectedValue == (_isNew ? 0 : _animal.AnimalId))
            {
                MessageBox.Show("Животное не может быть своим отцом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbFather.Focus();
                return;
            }

            _animal.AnimalNumber = txtNumber.Text;
            _animal.Breed = txtBreed.Text;
            _animal.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now;
            _animal.MotherId = (int?)cmbMother.SelectedValue;
            _animal.FatherId = (int?)cmbFather.SelectedValue;
            _animal.BreedCharacteristics = txtCharacteristics.Text;
            _animal.CurrentHealthStatus = txtHealth.Text;

            if (_isNew)
                _context.Animals.Add(_animal);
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