using System.Linq;
using System.Windows;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class LoginWindow : Window
    {
        private CheesedairyContext _context = new CheesedairyContext();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            var employee = _context.Employees.FirstOrDefault(emp => emp.Login == login && emp.PasswordHash == password);
            if (employee == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var mainWindow = new MainWindow(employee); // передаём сотрудника
            mainWindow.Show();
            this.Close();
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow(null); // гость
            mainWindow.Show();
            this.Close();
        }
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterEmployeeWindow();
            registerWindow.Owner = this;
            if (registerWindow.ShowDialog() == true)
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", 
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                txtLogin.Clear();
                txtPassword.Clear();
            }
        }
    }
}