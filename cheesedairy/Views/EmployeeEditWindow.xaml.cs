using System;
using System.Linq;
using System.Windows;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class EmployeeEditWindow : Window
    {
        private Employee _employee;
        private CheesedairyContext _context;
        private bool _isNew;
        private bool _isAdmin;

        public EmployeeEditWindow(Employee employee, CheesedairyContext context, bool isAdmin)
        {
            InitializeComponent();
            _context = context;
            _isAdmin = isAdmin;
            _isNew = employee == null;
            if (_isNew)
                _employee = new Employee();
            else
                _employee = employee;
            LoadCombos();
            DisplayData();
            if (!_isAdmin) DisableFields();
        }

        private void LoadCombos()
        {
            cmbRole.ItemsSource = _context.Roles.ToList();
        }

        private void DisplayData()
        {
            TitleText.Text = _isNew ? "Добавление сотрудника" : "Редактирование сотрудника";
            txtFullName.Text = _employee.FullName;
            if (_employee.RoleId != 0) cmbRole.SelectedValue = _employee.RoleId;
            txtLogin.Text = _employee.Login;
            txtPasswordHash.Text = _employee.PasswordHash;
            dpHireDate.SelectedDate = _employee.HireDate;
            dpBirthDate.SelectedDate = _employee.BirthDate;
            txtPhone.Text = _employee.Phone;
            chkIsActive.IsChecked = _employee.IsActive;
        }

        private void DisableFields()
        {
            txtFullName.IsEnabled = false;
            cmbRole.IsEnabled = false;
            txtLogin.IsEnabled = false;
            txtPasswordHash.IsEnabled = false;
            dpHireDate.IsEnabled = false;
            dpBirthDate.IsEnabled = false;
            txtPhone.IsEnabled = false;
            chkIsActive.IsEnabled = false;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || System.Text.RegularExpressions.Regex.IsMatch(txtFullName.Text, @"\d"))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbRole.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPasswordHash.Text))
            {
                MessageBox.Show("Введите пароль (хэш)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPasswordHash.Focus();
                return;
            }
            if (!dpHireDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату приёма на работу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpHireDate.Focus();
                return;
            }
            if (dpHireDate.SelectedDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата приёма не может быть в будущем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpHireDate.Focus();
                return;
            }
            if (dpBirthDate.SelectedDate.HasValue && dpBirthDate.SelectedDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpBirthDate.Focus();
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                // Простейшая проверка на цифры, скобки, дефисы, плюс – можно расширить
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text, @"^[\+\d\s\-\(\)]+$"))
                {
                    MessageBox.Show("Телефон содержит недопустимые символы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPhone.Focus();
                    return;
                }
            }
        _employee.FullName = txtFullName.Text;
            _employee.RoleId = (int)cmbRole.SelectedValue;
            _employee.Login = txtLogin.Text;
            _employee.PasswordHash = txtPasswordHash.Text;
            _employee.HireDate = dpHireDate.SelectedDate ?? DateTime.Now;
            _employee.BirthDate = dpBirthDate.SelectedDate;
            _employee.Phone = txtPhone.Text;
            _employee.IsActive = chkIsActive.IsChecked ?? true;

            if (_isNew)
                _context.Employees.Add(_employee);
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