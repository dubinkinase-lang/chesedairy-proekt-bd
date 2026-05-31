using System;
using System.Linq;
using System.Windows;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class RegisterEmployeeWindow : Window
    {
        private CheesedairyContext _context;

        public RegisterEmployeeWindow()
        {
            InitializeComponent();
            _context = new CheesedairyContext();
            LoadRoles();
            dpHireDate.SelectedDate = DateTime.Now;
        }

        private void LoadRoles()
        {
            cmbRole.ItemsSource = _context.Roles.ToList();
            cmbRole.SelectedIndex = 0;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || System.Text.RegularExpressions.Regex.IsMatch(txtFullName.Text, @"\d"))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }
            // Проверка уникальности логина
            if (_context.Employees.Any(e => e.Login == txtLogin.Text.Trim()))
            {
                MessageBox.Show("Сотрудник с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }
            if (txtPassword.Password != txtConfirmPassword.Password)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtConfirmPassword.Focus();
                return;
            }
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbRole.Focus();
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

            // Создание сотрудника
            var newEmployee = new Employee
            {
                FullName = txtFullName.Text.Trim(),
                Login = txtLogin.Text.Trim(),
                PasswordHash = txtPassword.Password, // В реальном проекте нужно хэшировать!
                RoleId = (int)cmbRole.SelectedValue,
                HireDate = dpHireDate.SelectedDate.Value,
                BirthDate = dpBirthDate.SelectedDate,
                Phone = txtPhone.Text.Trim(),
                IsActive = true
            };

            try
            {
                _context.Employees.Add(newEmployee);
                _context.SaveChanges();
                MessageBox.Show("Сотрудник успешно зарегистрирован", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}