using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class OrderEditWindow : Window
    {
        private Order _order;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public OrderEditWindow(Order order, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = order == null;
            if (_isNew)
                _order = new Order();
            else
                _order = order;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            cmbClient.ItemsSource = _context.Clients.ToList();
            cmbManager.ItemsSource = _context.Employees.Where(e => e.RoleId == 5).ToList();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление заказа" : "Редактирование заказа";
            if (!_isNew)
            {
                cmbClient.SelectedValue = _order.ClientId;
                dpOrderDate.SelectedDate = _order.OrderDate;
                cmbManager.SelectedValue = _order.SalesManagerId;
                cmbStatus.Text = _order.Status;
                txtTotalAmount.Text = _order.TotalAmount?.ToString();
            }
            else
            {
                dpOrderDate.SelectedDate = DateTime.Now;
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void DisableFields()
        {
            cmbClient.IsEnabled = false;
            dpOrderDate.IsEnabled = false;
            cmbManager.IsEnabled = false;
            cmbStatus.IsEnabled = false;
            txtTotalAmount.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbClient.Focus();
                return;
            }
            if (!dpOrderDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpOrderDate.Focus();
                return;
            }
            if (cmbManager.SelectedValue == null)
            {
                MessageBox.Show("Выберите менеджера по продажам", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbManager.Focus();
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtTotalAmount.Text))
            {
                if (!decimal.TryParse(txtTotalAmount.Text, out decimal amount) || amount < 0)
                {
                    MessageBox.Show("Сумма заказа должна быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTotalAmount.Focus();
                    return;
                }
            }
        _order.ClientId = (int)cmbClient.SelectedValue;
            _order.OrderDate = dpOrderDate.SelectedDate ?? DateTime.Now;
            _order.SalesManagerId = (int)cmbManager.SelectedValue;
            _order.Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (!string.IsNullOrWhiteSpace(txtTotalAmount.Text))
                _order.TotalAmount = decimal.Parse(txtTotalAmount.Text);

            if (_isNew)
                _context.Orders.Add(_order);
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