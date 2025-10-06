using System;

class Program
{
    static void Main()
    {
        VendingMachine vm = new();
        
        while (true)
        {
            ShowMainMenu(vm);
        }
    }
    
    static void ShowMainMenu(VendingMachine vm)
    {
        Console.Clear();
        Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
        Console.WriteLine("1. Показать товары");
        Console.WriteLine("2. Внести деньги и купить");
        Console.WriteLine("3. Администратор");
        Console.WriteLine("0. Выход");
        Console.Write("Выбор: ");
        
        switch (Console.ReadLine())
        {
            case "1":
                ShowProductsScreen(vm);
                break;
            case "2":
                ShowPurchaseScreen(vm);
                break;
            case "3":
                ShowAdminScreen(vm);
                break;
            case "0":
                Console.WriteLine("До новых встреч!");
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                WaitForKey();
                break;
        }
    }
    
    static void ShowProductsScreen(VendingMachine vm)
    {
        Console.Clear();
        Console.WriteLine("=== ДОСТУПНЫЕ ТОВАРЫ ===\n");
        vm.ShowProducts();
        Console.WriteLine("\nНажмите любую клавишу для возврата...");
        Console.ReadKey();
    }
    
    static void ShowPurchaseScreen(VendingMachine vm)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ПОКУПКА ТОВАРА ===");
            vm.ShowProducts();
            Console.WriteLine("\n1. Внести монету");
            Console.WriteLine("2. Выбрать товар");
            Console.WriteLine("3. Получить сдачу");
            Console.WriteLine("4. Отмена операции");
            Console.WriteLine("0. Назад в главное меню");
            Console.Write("Выбор: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    InsertCoinScreen(vm);
                    break;
                case "2":
                    BuyProductScreen(vm);
                    break;
                case "3":
                    vm.GiveChange();
                    WaitForKey();
                    break;
                case "4":
                    vm.Cancel();
                    WaitForKey();
                    return;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    WaitForKey();
                    break;
            }
        }
    }
    
    static void InsertCoinScreen(VendingMachine vm)
    {
        Console.Clear();
        Console.WriteLine("=== ВНЕСЕНИЕ МОНЕТ ===");
        Console.Write("Введите номинал монеты в рублях (5, 10, 50, 100, 200, 500): ");
        if (decimal.TryParse(Console.ReadLine(), out decimal coin))
        {
            vm.InsertCoin(coin);
        }
        else
        {
            Console.WriteLine("Неверный ввод.");
        }
        WaitForKey();
    }
    
    static void BuyProductScreen(VendingMachine vm)
    {
        Console.Clear();
        Console.WriteLine("=== ВЫБОР ТОВАРА ===");
        vm.ShowProducts();
        Console.Write("\nВведите номер товара: ");
        if (int.TryParse(Console.ReadLine(), out int index))
        {
            vm.BuyProduct(index);
        }
        else
        {
            Console.WriteLine("Неверный ввод.");
        }
        WaitForKey();
    }
    
    static void ShowAdminScreen(VendingMachine vm)
    {
        vm.AdminMenu();
    }
    
    static void WaitForKey()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}