using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace up1_wpf_Khokhlov
{
    /// <summary>
    /// Логика взаимодействия для z2.xaml
    /// </summary>
    public partial class z2 : Page
    {
        private Shop shop = new Shop();
        private ObservableCollection<Product> products = new ObservableCollection<Product>();
        public z2()
        {
            InitializeComponent();
            LvProducts.ItemsSource = products;
            UpdateUI();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text)) // Проверка названия
            {
                MessageBox.Show("Введите название товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price <= 0) // Проверка цены
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(TxtCount.Text, out int count) || count <= 0) // Проверка количества
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            shop.AddProduct(TxtName.Text, price, count);// Добавляем товар
            UpdateUI();
            TxtName.Clear();
            TxtPrice.Text = "0";
            TxtCount.Text = "0";
        }

        private void BtnSell_Click(object sender, RoutedEventArgs e)
        {
            if (CmbProducts.SelectedItem is Product selected)
            {
                if (!int.TryParse(TxtSellCount.Text, out int quantity) || quantity <= 0) // Получаем количество для продажи
                {
                    MessageBox.Show("Введите корректное количество для продажи!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                shop.SellProduct(selected.Name, quantity);
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Выберите товар для продажи!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void SellWithQuantity(int quantity) // Вспомогательный метод для продажи с указанным количеством
        {
            if (CmbProducts.SelectedItem is Product selected)
            {
                shop.SellProduct(selected.Name, quantity);
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Выберите товар для продажи!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void UpdateUI()
        {
            products.Clear();
            foreach (var product in shop.GetAllProducts())
            {
                products.Add(product);
            }
            var selectedProduct = CmbProducts.SelectedItem as Product;
            CmbProducts.ItemsSource = products;
            if (selectedProduct != null && products.Any(p => p.Name == selectedProduct.Name))
            {
                CmbProducts.SelectedItem = products.First(p => p.Name == selectedProduct.Name);
            }
            else if (products.Any())
            {
                CmbProducts.SelectedIndex = 0;
            }
            TblProfit.Text = $"{shop.Profit:F2} руб.";
            TxtSellCount.Text = "1";
        }

        private void BtnSell1_Click(object sender, RoutedEventArgs e) // Быстрая продажа 1 шт.
        {
            SellWithQuantity(1);
        }

        private void BtnSell3_Click(object sender, RoutedEventArgs e) // Быстрая продажа 3 шт.
        {
            SellWithQuantity(3);
        }

        private void BtnSell5_Click(object sender, RoutedEventArgs e) // Быстрая продажа 5 шт.
        {
            SellWithQuantity(5);
        }

        private void BtnSell10_Click(object sender, RoutedEventArgs e) // Быстрая продажа 10 шт.
        {
            SellWithQuantity(10);
        }
    }
}
