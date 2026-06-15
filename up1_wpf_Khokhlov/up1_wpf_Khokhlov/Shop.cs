using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace up1_wpf_Khokhlov
{
    internal class Shop //класс, представляющий магазин
    {
        private List<Product> products = new List<Product>();
        public decimal Profit { get; private set; } = 0;
        public void AddProduct(string name, decimal price, int count) //добавление товара
        {
            var existingProduct = products.FirstOrDefault(p => p.Name == name);

            if (existingProduct != null)
            {
                existingProduct.Count += count;
            }
            else
            {
                products.Add(new Product(name, price, count));
            }
        }
        public bool SellProduct(string name) //продажа товара по имени (одна штука)
        {
            return SellProduct(name, 1);
        }
        public bool SellProduct(string name, int quantity) //Продажа товара по имени с указанием количества
        {
            if (quantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var product = products.FirstOrDefault(p => p.Name == name);

            if (product == null)
            {
                MessageBox.Show("Товар не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (product.Sell(quantity))
            {
                Profit += product.Price * quantity;
                MessageBox.Show($"Продано {quantity} шт. товара \"{product.Name}\" на сумму {product.Price * quantity} руб.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            else
            {
                MessageBox.Show($"Недостаточно товара! Доступно: {product.Count} шт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
        public List<Product> GetAllProducts() //Получить все товары
        {
            return products.ToList();
        }
    }
}