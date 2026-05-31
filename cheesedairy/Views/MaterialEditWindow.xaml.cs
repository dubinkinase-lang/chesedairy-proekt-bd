using System;
using System.Windows;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class MaterialEditWindow : Window
    {
        private AuxiliaryMaterial _material;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public MaterialEditWindow(AuxiliaryMaterial material, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = material == null;
            if (_isNew)
                _material = new AuxiliaryMaterial();
            else
                _material = material;
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление материала" : "Редактирование материала";
            txtName.Text = _material.MaterialName;
            txtUnit.Text = _material.Unit;
            txtShelfLife.Text = _material.ShelfLifeDays.ToString();
            txtCurrentStock.Text = _material.CurrentStock.ToString();
            txtMinStock.Text = _material.MinStock.ToString();
        }

        private void DisableFields()
        {
            txtName.IsEnabled = false;
            txtUnit.IsEnabled = false;
            txtShelfLife.IsEnabled = false;
            txtCurrentStock.IsEnabled = false;
            txtMinStock.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Обязательные поля
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название материала", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Введите единицу измерения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUnit.Focus();
                return;
            }
            if (!int.TryParse(txtShelfLife.Text, out int shelfLife) || shelfLife <= 0)
            {
                MessageBox.Show("Срок хранения должен быть положительным целым числом (дней)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtShelfLife.Focus();
                return;
            }
            if (!decimal.TryParse(txtCurrentStock.Text, out decimal stock) || stock < 0)
            {
                MessageBox.Show("Текущий остаток должен быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCurrentStock.Focus();
                return;
            }
            if (!decimal.TryParse(txtMinStock.Text, out decimal minStock) || minStock < 0)
            {
                MessageBox.Show("Минимальный запас должен быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMinStock.Focus();
                return;
            }

            _material.MaterialName = txtName.Text;
            _material.Unit = txtUnit.Text;
            _material.ShelfLifeDays = int.Parse(txtShelfLife.Text);
            _material.CurrentStock = decimal.Parse(txtCurrentStock.Text);
            _material.MinStock = decimal.Parse(txtMinStock.Text);

            if (_isNew)
                _context.AuxiliaryMaterials.Add(_material);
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