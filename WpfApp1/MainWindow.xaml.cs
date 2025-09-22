using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private List<Product> products = new List<Product>();
        private int nextCode = 1001; // Начинаем с 1001 (первая цифра 1 + уникальность)

        public MainWindow()
        {
            InitializeComponent();
            InitializeTestData();
            RefreshProductsList();
        }

        private void InitializeTestData()
        {
            // Добавляем 5 тестовых товаров
            AddProduct("Ноутбук ASUS", 45000, 10, "Электроника");
            AddProduct("Мышь беспроводная", 1200, 25, "Электроника");
            AddProduct("Футболка хлопковая", 1500, 50, "Одежда");
            AddProduct("Кофе молотый", 500, 30, "Продукты");
            AddProduct("Наушники Sony", 8000, 15, "Электроника");
        }

        private void AddProduct(string name, decimal price, int quantity, string category)
        {
            var product = new Product
            {
                Code = nextCode.ToString(),
                Name = name,
                Price = price,
                Quantity = quantity,
                Category = category,
                InStock = quantity > 0
            };

            products.Add(product);
            nextCode++;
        }

        private void RefreshProductsList()
        {
            ProductsDataGrid.ItemsSource = null;
            ProductsDataGrid.ItemsSource = products;
            StatusTextBlock.Text = $"Всего товаров: {products.Count}";
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ProductDialog();
            if (dialog.ShowDialog() == true)
            {
                AddProduct(dialog.ProductName, dialog.Price, dialog.Quantity, dialog.Category);
                RefreshProductsList();
                MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{selectedProduct.Name}'?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    products.Remove(selectedProduct);
                    RefreshProductsList();
                    MessageBox.Show("Товар успешно удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OrderSupplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                var dialog = new QuantityDialog("Заказ поставки", "Введите количество для заказа:");
                if (dialog.ShowDialog() == true)
                {
                    selectedProduct.Quantity += dialog.Quantity;
                    selectedProduct.InStock = selectedProduct.Quantity > 0;
                    RefreshProductsList();
                    MessageBox.Show($"Поставка заказана! Новое количество: {selectedProduct.Quantity}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для заказа поставки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SellProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                if (!selectedProduct.InStock)
                {
                    MessageBox.Show("Товара нет в наличии!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new QuantityDialog("Продажа товара", "Введите количество для продажи:");
                if (dialog.ShowDialog() == true)
                {
                    if (dialog.Quantity > selectedProduct.Quantity)
                    {
                        MessageBox.Show($"Недостаточно товара! Доступно: {selectedProduct.Quantity}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    selectedProduct.Quantity -= dialog.Quantity;
                    selectedProduct.InStock = selectedProduct.Quantity > 0;
                    RefreshProductsList();

                    decimal total = selectedProduct.Price * dialog.Quantity;
                    MessageBox.Show($"Товар продан! Итоговая сумма: {total:C}\nОстаток: {selectedProduct.Quantity}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для продажи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            int searchType = SearchTypeComboBox.SelectedIndex;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Введите текст для поиска!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IEnumerable<Product> results;

            // Заменяем switch expression на традиционный switch statement
            switch (searchType)
            {
                case 0: // По коду
                    results = products.Where(p => p.Code.ToLower().Contains(searchText));
                    break;
                case 1: // По названию
                    results = products.Where(p => p.Name.ToLower().Contains(searchText));
                    break;
                case 2: // По категории
                    results = products.Where(p => p.Category.ToLower().Contains(searchText));
                    break;
                default:
                    results = products;
                    break;
            }

            ProductsDataGrid.ItemsSource = results.ToList();
            StatusTextBlock.Text = $"Найдено товаров: {results.Count()}";
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            RefreshProductsList();
        }
    }

    public class Product
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool InStock { get; set; }
        public string Category { get; set; }
    }
}