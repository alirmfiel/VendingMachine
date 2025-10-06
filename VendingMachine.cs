using System;
using System.Collections.Generic;
using System.Linq;

public class VendingMachine
{
    private List<Product> products = new List<Product>();
    private decimal balance = 0m; 
    private decimal collectedMoney = 0m; 

    private readonly decimal[] validCoins = { 5m, 10m, 20m, 50m, 100m, 200m, 500m };

    public VendingMachine()
    {
        products.Add(new Product("Брауни", 60m, 3));
        products.Add(new Product("Вода", 70m, 2));
        products.Add(new Product("Чипсы Lays", 75m, 7));
        products.Add(new Product("M&M's", 65m, 12));
        products.Add(new Product("Twix", 90m, 5));
    }

    public void ShowProducts()
    {
        Console.WriteLine("\n--- Доступные товары ---");
        for (int i = 0; i < products.Count; i++)
        {
            var p = products[i];
            Console.WriteLine($"{i + 1}. {p.Name} — {p.Price:F2} руб. ({p.Quantity} шт.)");
        }
        Console.WriteLine($"Баланс: {balance:F2} руб.");
    }

    public void InsertCoin(decimal coin)
    {
        if (validCoins.Contains(coin))
        {
            balance += coin;
            Console.WriteLine($"Внесено: {coin:F2} руб. | Баланс: {balance:F2} руб.");
        }
        else
        {
            Console.WriteLine("Неверный номинал. Доступные номиналы: " + string.Join(", ", validCoins.Select(c => c.ToString("F2"))));
        }
    }

    public void BuyProduct(int index)
    {
        if (index < 1 || index > products.Count)
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        var product = products[index - 1];

        if (product.Quantity == 0)
        {
            Console.WriteLine("Товар закончился.");
            return;
        }

        if (balance >= product.Price)
        {
            balance -= product.Price;
            product.Quantity--;
            collectedMoney += product.Price;
            Console.WriteLine($"Вы купили {product.Name}. Остаток баланса: {balance:F2} руб.");
        }
        else
        {
            Console.WriteLine($"Анлак. Недостаточно средств. Нужно: {product.Price:F2} руб.");
        }
    }
    
    public void GiveChange()
    {
        if (balance > 0)
        {
            Console.WriteLine($"Ваша сдача: {balance:F2} руб.");
            balance = 0m;
        }
        else
        {
            Console.WriteLine("Сдачи нет.");
        }
    }

    public void Cancel()
    {
        Console.WriteLine($"Операция отменена. Возврат: {balance:F2} руб.");
        balance = 0m;
    }

    public void AdminMenu()
    {
        Console.Write("Введите PIN-код администратора: ");
        string pin = Console.ReadLine();
        
        if (pin != "1234")
        {
            Console.WriteLine("Неверный PIN.");
            WaitForKey(); 
            return;
        }

        while (true)
        {
            Console.Clear(); 
            Console.WriteLine("\n--- Админ-меню ---");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Пополнить товар");
            Console.WriteLine("3. Посмотреть выручку");
            Console.WriteLine("4. Обнулить выручку");
            Console.WriteLine("0. Выход");

            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    RefillProduct();
                    break;
                case "3":
                    Console.WriteLine($"Текущая выручка: {collectedMoney:F2} руб.");
                    WaitForKey();
                    break;
                case "4":
                    collectedMoney = 0m;
                    Console.WriteLine("Выручка обнулена.");
                    WaitForKey();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    WaitForKey();
                    break;
            }
        }
    }
    private void WaitForKey()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
    private void AddProduct()
    {
        Console.Write("Название: ");
        string name = Console.ReadLine();

        Console.Write("Цена в рублях (например, 35.50): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Неверная цена.");
            return;
        }

        Console.Write("Количество: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Неверное количество.");
            return;
        }

        products.Add(new Product(name, price, quantity));
        Console.WriteLine("Товар добавлен.");
    }

    private void RefillProduct()
    {
        ShowProducts();
        Console.Write("Введите номер товара: ");
        if (!int.TryParse(Console.ReadLine(), out int index))
        {
            Console.WriteLine("Неверный номер.");
            return;
        }

        if (index < 1 || index > products.Count)
        {
            Console.WriteLine("Товар не найден.");
            return;
        }

        Console.Write("Добавить количество: ");
        if (!int.TryParse(Console.ReadLine(), out int qty))
        {
            Console.WriteLine("Неверное число.");
            return;
        }

        products[index - 1].Quantity += qty;
        Console.WriteLine("Товар пополнен.");
    }
}
