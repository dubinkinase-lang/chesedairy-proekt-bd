using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using cheesedairy.Models;

namespace cheesedairy.Views
{
    public partial class MainWindow : Window
    {
        private CheesedairyContext _context;
        private Employee _currentUser;
        private bool _isGuest;

        public MainWindow(Employee user)
        {
            InitializeComponent();
            _context = new CheesedairyContext();
            _currentUser = user;
            _isGuest = (user == null);
            ConfigureVisibilityByRole();
            LoadAllData();
            SetUserInfo();
        }

        private void ConfigureVisibilityByRole()
        {
            if (_isGuest)
            {
                // Гость: только просмотр продукции (молоко и сыр)
                // Скрываем все вкладки, кроме продуктов и молока
                tabAnimals.Visibility = Visibility.Collapsed;
                tabMaterials.Visibility = Visibility.Collapsed;
                tabClients.Visibility = Visibility.Collapsed;
                tabOrders.Visibility = Visibility.Collapsed;
                tabSales.Visibility = Visibility.Collapsed;
                tabEmployees.Visibility = Visibility.Collapsed;
                tabAccessLogs.Visibility = Visibility.Collapsed;

                // Вкладки продукции оставляем видимыми
                tabProducts.Visibility = Visibility.Visible;
                tabMilk.Visibility = Visibility.Visible;

                // Скрываем все кнопки редактирования
                HideAllButtons();
                return;
            }

            switch (_currentUser.RoleId)
            {
                case 1: // Администратор - всё видно, все кнопки активны
                    ShowAllButtons();
                    break;

                case 2: // Ветеринар (пользователь) - только животные и продукция, редактирование без удаления
                    HideAllButtons();
                    btnAddAnimal.Visibility = Visibility.Visible;
                    btnEditAnimal.Visibility = Visibility.Visible;
                    btnAddProduct.Visibility = Visibility.Visible;
                    btnEditProduct.Visibility = Visibility.Visible;
                    tabMaterials.Visibility = Visibility.Collapsed;
                    tabClients.Visibility = Visibility.Collapsed;
                    tabOrders.Visibility = Visibility.Collapsed;
                    tabSales.Visibility = Visibility.Collapsed;
                    tabEmployees.Visibility = Visibility.Collapsed;
                    tabAccessLogs.Visibility = Visibility.Collapsed;
                    break;

                case 5: // Менеджер по продажам - продукты, заказы, продажи, клиенты (CRUD)
                    HideAllButtons();
                    btnAddProduct.Visibility = Visibility.Visible;
                    btnEditProduct.Visibility = Visibility.Visible;
                    btnDeleteProduct.Visibility = Visibility.Visible;
                    btnAddOrder.Visibility = Visibility.Visible;
                    btnEditOrder.Visibility = Visibility.Visible;
                    btnDeleteOrder.Visibility = Visibility.Visible;
                    btnAddSale.Visibility = Visibility.Visible;
                    btnEditSale.Visibility = Visibility.Visible;
                    btnDeleteSale.Visibility = Visibility.Visible;
                    btnAddClient.Visibility = Visibility.Visible;
                    btnEditClient.Visibility = Visibility.Visible;
                    btnDeleteClient.Visibility = Visibility.Visible;
                    tabAnimals.Visibility = Visibility.Collapsed;
                    tabMilk.Visibility = Visibility.Collapsed;
                    tabMaterials.Visibility = Visibility.Collapsed;
                    tabEmployees.Visibility = Visibility.Collapsed;
                    tabAccessLogs.Visibility = Visibility.Collapsed;
                    break;

                default:
                    HideAllButtons();
                    break;
            }
        }

        private void HideAllButtons()
        {
            btnAddAnimal.Visibility = Visibility.Collapsed;
            btnEditAnimal.Visibility = Visibility.Collapsed;
            btnDeleteAnimal.Visibility = Visibility.Collapsed;
            btnAddProduct.Visibility = Visibility.Collapsed;
            btnEditProduct.Visibility = Visibility.Collapsed;
            btnDeleteProduct.Visibility = Visibility.Collapsed;
            btnAddMilk.Visibility = Visibility.Collapsed;
            btnEditMilk.Visibility = Visibility.Collapsed;
            btnDeleteMilk.Visibility = Visibility.Collapsed;
            btnAddMaterial.Visibility = Visibility.Collapsed;
            btnEditMaterial.Visibility = Visibility.Collapsed;
            btnDeleteMaterial.Visibility = Visibility.Collapsed;
            btnAddClient.Visibility = Visibility.Collapsed;
            btnEditClient.Visibility = Visibility.Collapsed;
            btnDeleteClient.Visibility = Visibility.Collapsed;
            btnAddOrder.Visibility = Visibility.Collapsed;
            btnEditOrder.Visibility = Visibility.Collapsed;
            btnDeleteOrder.Visibility = Visibility.Collapsed;
            btnAddSale.Visibility = Visibility.Collapsed;
            btnEditSale.Visibility = Visibility.Collapsed;
            btnDeleteSale.Visibility = Visibility.Collapsed;
            btnAddEmployee.Visibility = Visibility.Collapsed;
            btnEditEmployee.Visibility = Visibility.Collapsed;
            btnDeleteEmployee.Visibility = Visibility.Collapsed;
        }

        private void ShowAllButtons()
        {
            btnAddAnimal.Visibility = Visibility.Visible;
            btnEditAnimal.Visibility = Visibility.Visible;
            btnDeleteAnimal.Visibility = Visibility.Visible;
            btnAddProduct.Visibility = Visibility.Visible;
            btnEditProduct.Visibility = Visibility.Visible;
            btnDeleteProduct.Visibility = Visibility.Visible;
            btnAddMilk.Visibility = Visibility.Visible;
            btnEditMilk.Visibility = Visibility.Visible;
            btnDeleteMilk.Visibility = Visibility.Visible;
            btnAddMaterial.Visibility = Visibility.Visible;
            btnEditMaterial.Visibility = Visibility.Visible;
            btnDeleteMaterial.Visibility = Visibility.Visible;
            btnAddClient.Visibility = Visibility.Visible;
            btnEditClient.Visibility = Visibility.Visible;
            btnDeleteClient.Visibility = Visibility.Visible;
            btnAddOrder.Visibility = Visibility.Visible;
            btnEditOrder.Visibility = Visibility.Visible;
            btnDeleteOrder.Visibility = Visibility.Visible;
            btnAddSale.Visibility = Visibility.Visible;
            btnEditSale.Visibility = Visibility.Visible;
            btnDeleteSale.Visibility = Visibility.Visible;
            btnAddEmployee.Visibility = Visibility.Visible;
            btnEditEmployee.Visibility = Visibility.Visible;
            btnDeleteEmployee.Visibility = Visibility.Visible;
        }

        private void SetUserInfo()
        {
            if (_isGuest)
                txtUserInfo.Text = "Гость (только просмотр)";
            else
                txtUserInfo.Text = $"{_currentUser.FullName} | {_currentUser.Role?.RoleName}";
        }

        private void LoadAllData()
        {
            LoadAnimals();
            LoadProducts();
            LoadMilkBatches();
            LoadMaterials();
            LoadClients();
            LoadOrders();
            LoadSales();
            LoadEmployees();
            LoadAccessLogs();
        }

        private void LoadAnimals() => dgAnimals.ItemsSource = _context.Animals.ToList();
        private void LoadProducts() => dgProducts.ItemsSource = _context.ProductionBatches.Include(p => p.Recipe).Include(p => p.ResponsibleCheesemaker).ToList();
        private void LoadMilkBatches() => dgMilkBatches.ItemsSource = _context.MilkBatches.Include(m => m.SourceAnimal).ToList();
        private void LoadMaterials() => dgMaterials.ItemsSource = _context.AuxiliaryMaterials.ToList();
        private void LoadClients() => dgClients.ItemsSource = _context.Clients.ToList();
        private void LoadOrders() => dgOrders.ItemsSource = _context.Orders.Include(o => o.Client).ToList();
        private void LoadSales() => dgSales.ItemsSource = _context.Sales.Include(s => s.Employee).Include(s => s.Client).ToList();
        private void LoadEmployees() => dgEmployees.ItemsSource = _context.Employees.Include(e => e.Role).ToList();
        private void LoadAccessLogs() => dgAccessLogs.ItemsSource = _context.AccessLogs.Include(l => l.Employee).ToList();

        // ---------- Обработчики животных ----------
        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            var win = new AnimalEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadAnimals();
        }

        private void EditAnimal_Click(object sender, RoutedEventArgs e)
        {
            var animal = (Animal)dgAnimals.SelectedItem;
            if (animal == null) { MessageBox.Show("Выберите животное"); return; }
            var win = new AnimalEditWindow(animal, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadAnimals();
        }

        private void DeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            var animal = (Animal)dgAnimals.SelectedItem;
            if (animal == null) return;
            if (MessageBox.Show($"Удалить животное {animal.AnimalNumber}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Animals.Remove(animal);
                _context.SaveChanges();
                LoadAnimals();
            }
        }

        // ---------- Обработчики продукции ----------
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductionBatchEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadProducts();
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = (ProductionBatch)dgProducts.SelectedItem;
            if (product == null) { MessageBox.Show("Выберите партию"); return; }
            var win = new ProductionBatchEditWindow(product, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadProducts();
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = (ProductionBatch)dgProducts.SelectedItem;
            if (product == null) return;
            if (MessageBox.Show($"Удалить партию сыра {product.Recipe?.CheeseTypeName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.ProductionBatches.Remove(product);
                _context.SaveChanges();
                LoadProducts();
            }
        }

        // ---------- Обработчики молока ----------
        private void AddMilk_Click(object sender, RoutedEventArgs e)
        {
            var win = new MilkBatchEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadMilkBatches();
        }

        private void EditMilk_Click(object sender, RoutedEventArgs e)
        {
            var milk = (MilkBatch)dgMilkBatches.SelectedItem;
            if (milk == null) { MessageBox.Show("Выберите партию молока"); return; }
            var win = new MilkBatchEditWindow(milk, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadMilkBatches();
        }

        private void DeleteMilk_Click(object sender, RoutedEventArgs e)
        {
            var milk = (MilkBatch)dgMilkBatches.SelectedItem;
            if (milk == null) return;
            if (MessageBox.Show($"Удалить партию молока от {milk.ReceiptDate:dd.MM.yyyy}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.MilkBatches.Remove(milk);
                _context.SaveChanges();
                LoadMilkBatches();
            }
        }

        // ---------- Обработчики материалов ----------
        private void AddMaterial_Click(object sender, RoutedEventArgs e)
        {
            var win = new MaterialEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadMaterials();
        }

        private void EditMaterial_Click(object sender, RoutedEventArgs e)
        {
            var material = (AuxiliaryMaterial)dgMaterials.SelectedItem;
            if (material == null) { MessageBox.Show("Выберите материал"); return; }
            var win = new MaterialEditWindow(material, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadMaterials();
        }

        private void DeleteMaterial_Click(object sender, RoutedEventArgs e)
        {
            var material = (AuxiliaryMaterial)dgMaterials.SelectedItem;
            if (material == null) return;
            if (MessageBox.Show($"Удалить материал {material.MaterialName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.AuxiliaryMaterials.Remove(material);
                _context.SaveChanges();
                LoadMaterials();
            }
        }

        // ---------- Обработчики клиентов ----------
        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new ClientEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadClients();
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)dgClients.SelectedItem;
            if (client == null) { MessageBox.Show("Выберите клиента"); return; }
            var win = new ClientEditWindow(client, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadClients();
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)dgClients.SelectedItem;
            if (client == null) return;
            if (MessageBox.Show($"Удалить клиента {client.ClientName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
                LoadClients();
            }
        }

        // ---------- Обработчики заказов ----------
        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var win = new OrderEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadOrders();
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)dgOrders.SelectedItem;
            if (order == null) { MessageBox.Show("Выберите заказ"); return; }
            var win = new OrderEditWindow(order, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadOrders();
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)dgOrders.SelectedItem;
            if (order == null) return;
            if (MessageBox.Show($"Удалить заказ №{order.OrderId}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
                LoadOrders();
            }
        }

        // ---------- Обработчики продаж ----------
        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            var win = new SaleEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadSales();
        }

        private void EditSale_Click(object sender, RoutedEventArgs e)
        {
            var sale = (Sale)dgSales.SelectedItem;
            if (sale == null) { MessageBox.Show("Выберите продажу"); return; }
            var win = new SaleEditWindow(sale, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadSales();
        }

        private void DeleteSale_Click(object sender, RoutedEventArgs e)
        {
            var sale = (Sale)dgSales.SelectedItem;
            if (sale == null) return;
            if (MessageBox.Show($"Удалить продажу №{sale.SaleId}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Sales.Remove(sale);
                _context.SaveChanges();
                LoadSales();
            }
        }

        // ---------- Обработчики сотрудников ----------
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var win = new EmployeeEditWindow(null, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadEmployees();
        }

        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            var emp = (Employee)dgEmployees.SelectedItem;
            if (emp == null) { MessageBox.Show("Выберите сотрудника"); return; }
            var win = new EmployeeEditWindow(emp, _context, _currentUser?.RoleId == 1);
            if (win.ShowDialog() == true) LoadEmployees();
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            var emp = (Employee)dgEmployees.SelectedItem;
            if (emp == null) return;
            if (MessageBox.Show($"Удалить сотрудника {emp.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
                LoadEmployees();
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}