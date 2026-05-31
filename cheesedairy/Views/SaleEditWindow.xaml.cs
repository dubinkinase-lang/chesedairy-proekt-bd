using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class SaleEditWindow : Window
    {
        private Sale _sale;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public SaleEditWindow(Sale sale, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = sale == null;
            if (_isNew)
                _sale = new Sale();
            else
                _sale = sale;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            cmbEmployee.ItemsSource = _context.Employees.ToList();
            cmbClient.ItemsSource = _context.Clients.ToList();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление продажи" : "Редактирование продажи";
            if (!_isNew)
            {
                dpSaleDate.SelectedDate = _sale.SaleDate;
                cmbEmployee.SelectedValue = _sale.EmployeeId;
                if (_sale.ClientId.HasValue) cmbClient.SelectedValue = _sale.ClientId;
                cmbChannel.Text = _sale.Channel;
                txtTotalAmount.Text = _sale.TotalAmount.ToString();
            }
            else
            {
                dpSaleDate.SelectedDate = DateTime.Now;
                cmbChannel.SelectedIndex = 0;
            }
        }

        private void DisableFields()
        {
            dpSaleDate.IsEnabled = false;
            cmbEmployee.IsEnabled = false;
            cmbClient.IsEnabled = false;
            cmbChannel.IsEnabled = false;
            txtTotalAmount.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!dpSaleDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату продажи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpSaleDate.Focus();
                return;
            }
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника, оформившего продажу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbEmployee.Focus();
                return;
            }
            if (cmbChannel.SelectedItem == null)
            {
                MessageBox.Show("Выберите канал продажи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbChannel.Focus();
                return;
            }
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Сумма продажи должна быть положительным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTotalAmount.Focus();
                return;
            }
        _sale.SaleDate = dpSaleDate.SelectedDate ?? DateTime.Now;
            _sale.EmployeeId = (int)cmbEmployee.SelectedValue;
            _sale.ClientId = (int?)cmbClient.SelectedValue;
            _sale.Channel = (cmbChannel.SelectedItem as ComboBoxItem)?.Content.ToString();
            _sale.TotalAmount = decimal.Parse(txtTotalAmount.Text);

            if (_isNew)
                _context.Sales.Add(_sale);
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