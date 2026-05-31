using System;
using System.Windows;
using System.Windows.Controls;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class ClientEditWindow : Window
    {
        private Client _client;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public ClientEditWindow(Client client, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = client == null;
            if (_isNew)
                _client = new Client();
            else
                _client = client;
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление клиента" : "Редактирование клиента";
            txtName.Text = _client.ClientName;
            cmbType.Text = _client.ClientType;
            txtContact.Text = _client.ContactPerson;
            txtPhone.Text = _client.Phone;
            txtDiscount.Text = _client.DiscountPercent?.ToString();
            txtPriority.Text = _client.Priority?.ToString();
        }

        private void DisableFields()
        {
            txtName.IsEnabled = false;
            cmbType.IsEnabled = false;
            txtContact.IsEnabled = false;
            txtPhone.IsEnabled = false;
            txtDiscount.IsEnabled = false;
            txtPriority.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }
            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbType.Focus();
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                if (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Скидка должна быть числом от 0 до 100", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDiscount.Focus();
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(txtPriority.Text))
            {
                if (!int.TryParse(txtPriority.Text, out int priority) || priority <= 0)
                {
                    MessageBox.Show("Приоритет должен быть положительным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPriority.Focus();
                    return;
                }
            }

        _client.ClientName = txtName.Text;
            _client.ClientType = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString();
            _client.ContactPerson = txtContact.Text;
            _client.Phone = txtPhone.Text;
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
                _client.DiscountPercent = decimal.Parse(txtDiscount.Text);
            if (!string.IsNullOrWhiteSpace(txtPriority.Text))
                _client.Priority = int.Parse(txtPriority.Text);

            if (_isNew)
                _context.Clients.Add(_client);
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