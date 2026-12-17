
using System;
using System.Collections.Generic;

public class Entity //сущность, объект нашей фермы
{
    public string Name { get; set; }
    public int Price { get; set; }

    public Entity(string name, int price)
    {
        Name = name;
        Price = price;
    }
}

public class Plant : Entity //растения
{
    public int GrowingTime { get; set; }
    public int GrowNow { get; set; }
    private bool IsWatered = false;

    public Plant(string name, int time, int price) : base(name, price)
    {
        GrowingTime = time;
        GrowNow = 0;
    }

    public bool IsReady() //проверка выросло ли растение
    {
        if (GrowNow < GrowingTime) return false;
        else return true;
    }

    public void Water()
    {
        IsWatered = true;
    }

    public void Grow()
    {
        if (IsReady() == false && IsWatered == true)
        {
            GrowNow++;
            IsWatered = false;
        }
    }
}

public class Animal : Entity //животные
{
    public string ProductName { get; set; }
    public int ProductPrice { get; set; }
    private bool IsFed = false;
    private int Production = 2;
    private int timer = 0;

    public Animal(string name, string prod, int price, int prodPrice) : base(name, price)
    {
        ProductName = prod;
        ProductPrice = prodPrice;
    }

    public Product Produce() //производство продукта
    {
        if (IsFed == false) return null;

        timer++;
        IsFed = false;

        if (timer >= Production)
        {
            timer = 0;
            return new Product(ProductName, ProductPrice);
        }

        return null;
    }

    public void Feed()
    {
        IsFed = true;
    }
}

public class Product //продукт, производимый животным
{
    public string Name { get; set; }
    public int Price { get; set; }

    public Product(string name, int price)
    {
        Name = name;
        Price = price;
    }
}

public class Plot //участок
{
    public Plant Plant { get; private set; }
    public Animal Animal { get; private set; }

    public bool Seed(Plant p) //проверка на возможность посадить/разместить растение на участке
    {
        if (Plant != null || Animal != null) return false;
        Plant = p;
        return true;
    }

    public bool PlaceAnimal(Animal a) //проверка на возможность разместить животное на участке
    {
        if (Plant != null || Animal != null) return false;
        Animal = a;
        return true;
    }

    public Product Harvest() //сбор урожая
    {
        if (Plant == null || Plant.IsReady() == false) return null;
        Product product = new Product(Plant.Name, Plant.Price);
        Plant = null;
        return product;
    }
}

public class Farm //сама ферма
{
    public List<Plot> Plots { get; set; } //список всех участков
    public List<Product> Products { get; set; } //список полученных продуктов
    public int Money { get; private set; } //наши денюжки

    public Farm(int money, int plotsCount)
    {
        Money = money;
        Plots = new List<Plot>();
        Products = new List<Product>();

        for (int i = 0; i < plotsCount; i++) //создание самостоятельного участка + добавление его в список
        {
            Plots.Add(new Plot());
        }
    }

    public bool SpendMoney(int amount) //тратим денюжки на покупки для фермы
    {
        if (amount <= 0 || Money < amount) return false;
        Money -= amount;
        return true;
    }

    public void AddMoney(int amount) //получаем денюжки от продажи
    {
        if (amount > 0) Money += amount;
    }
}

public class GameProcess //здесь команды для игрового процесса
{
    private Farm farm;
    private const int WaterCost = 5;
    private const int FeedCost = 5;

    public GameProcess(Farm farm)
    {
        this.farm = farm;
    }

    public void StartGame() //приветствие пользователя
    {
        Console.WriteLine("Добро пожаловать на ферму! <3");
        Console.WriteLine("(\\__/)\r\n(='.'=)\r\n(\")_(\")");
        ShowStatus();
    }

    public void NextTurn() //переход на следующий ход
    {
        foreach (Plot plot in farm.Plots)
        {
            if (plot.Plant != null) plot.Plant.Grow(); //рост растений

            if (plot.Animal != null) //производство продукции животными
            {
                Product product = plot.Animal.Produce();
                if (product != null) farm.Products.Add(product);
            }
        }

        Console.WriteLine("Ваш новый ход!<3");
    }

    public bool BuyPlant(Plant plant, int plotIndex) //покупка и посадка растения
    {
        if (plant == null) return false;
        if (plotIndex < 0 || plotIndex >= farm.Plots.Count) return false;
        if (farm.Money < plant.Price) return false;
        if (farm.Plots[plotIndex].Seed(plant) == false) return false;
        farm.SpendMoney(plant.Price);
        return true;
    }

    public bool BuyAnimal(Animal animal, int plotIndex) //покупка и размещение животного
    {
        if (animal == null) return false;
        if (plotIndex < 0 || plotIndex >= farm.Plots.Count) return false;
        if (farm.Money < animal.Price) return false;
        if (farm.Plots[plotIndex].PlaceAnimal(animal) == false) return false;
        farm.SpendMoney(animal.Price);
        return true;
    }

    public bool Harvest(int plotIndex) //сбор урожая
    {
        if (plotIndex < 0 || plotIndex >= farm.Plots.Count) return false;
        Product product = farm.Plots[plotIndex].Harvest();
        if (product == null) return false;
        farm.Products.Add(product);
        return true;
    }

    public bool SellProduct(string productName) //продажа продукции
    {
        int total = 0;
        bool found = false;

        foreach (Product product in farm.Products)
        {
            if (product.Name == productName)
            {
                total += product.Price;
                found = true;
            }
        }

        if (found == false) return false;

        for (int i = farm.Products.Count - 1; i >= 0; i--)
        {
            if (farm.Products[i].Name == productName)
            {
                farm.Products.RemoveAt(i);
            }
        }

        farm.AddMoney(total);
        return true;
    }

    public bool WaterPlant(int plotIndex) //полив растения(полито/не полито)
    {
        if (plotIndex < 0 || plotIndex >= farm.Plots.Count) return false; //проверка на существование участка, который мы поливаем
        Plant plant = farm.Plots[plotIndex].Plant;
        if (plant == null || farm.SpendMoney(WaterCost) == false) return false; //хватает ли нам денюжек
        plant.Water();
        return true;
    }

    public bool FeedAnimal(int plotIndex) //кормление животного
    {
        if (plotIndex < 0 || plotIndex >= farm.Plots.Count) return false; //проверка на существование участка, на котором кормим
        Animal animal = farm.Plots[plotIndex].Animal;
        if (animal == null || farm.SpendMoney(FeedCost) == false) return false; //хватает ли нам денюжек
        animal.Feed();
        return true;
    }

    public bool BuyPlot(int price) //покупка нового участка
    {
        if (price <= 0) return false;
        if (farm.SpendMoney(price) == false) return false;
        farm.Plots.Add(new Plot());
        return true;
    }

    public void ShowStatus() //отображение состояния фермы
    {
        Console.WriteLine($"Баланс: {farm.Money}");
        Console.WriteLine($"Количество участков: {farm.Plots.Count}");
        Console.WriteLine($"Продукция на складе: {farm.Products.Count}");

        for (int i = 0; i < farm.Plots.Count; i++)
        {
            Plot plot = farm.Plots[i];
            Console.WriteLine($"Участок {i + 1}:");

            if (plot.Plant != null) Console.WriteLine($"Растение: {plot.Plant.Name}");
            if (plot.Animal != null) Console.WriteLine($"Животное: {plot.Animal.Name}");
            if (plot.Plant == null && plot.Animal == null) Console.WriteLine("Свободен");
        }
    }
}

public class Program
{
    public static void Main()
    {
        Farm farm = new Farm(100, 3); //создание фермы с 100 денюжками и 3 участками
        GameProcess game = new GameProcess(farm);

        game.StartGame();

        bool playing = true;

        while (playing)
        {
            Console.WriteLine("\n МЕНЮ ФЕРМЫ   \n ^__^\r\n (oo)\\_______\r\n (__)\\       )\\/\\\r\n     ||----w |\r\n     ||     ||");
            Console.WriteLine("Купить растение - 1");
            Console.WriteLine("Купить животное - 2");
            Console.WriteLine("Полить растение - 3");
            Console.WriteLine("Покормить животное - 4");
            Console.WriteLine("Собрать урожай - 5");
            Console.WriteLine("Продать продукцию - 6");
            Console.WriteLine("Купить новый участок - 7");
            Console.WriteLine("Показать состояние фермы - 9");
            Console.WriteLine("Выйти из игры - 0");
            Console.Write("Выберите действие: ");

            int choice = int.Parse(Console.ReadLine());
            bool nextTurn = false;

            switch (choice)
            {
                case 1: //покупка растения
                    Console.WriteLine("1. Пшеница (15 монет)");
                    Console.WriteLine("2. Кукуруза (20 монет)");
                    Console.Write("Выберите растение: ");

                    int plantChoice = int.Parse(Console.ReadLine());
                    Plant plant = null;

                    if (plantChoice == 1) plant = new Plant("Пшеница", 2, 15);
                    else if (plantChoice == 2) plant = new Plant("Кукуруза", 3, 20);
                    else
                    {
                        Console.WriteLine("Такого растения нет!");
                        break;
                    }

                    Console.Write("На какой участок посадить? ");
                    int plantPlot = int.Parse(Console.ReadLine());

                    if (game.BuyPlant(plant, plantPlot - 1) == true)
                    {
                        Console.WriteLine("Растение успешно посажено!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось посадить растение. Проверьте деньги и участок.");
                    }
                    break;

                case 2: //покупка животного
                    Console.WriteLine("1. Корова (50 монет)");
                    Console.WriteLine("2. Курица (25 монет)");
                    Console.Write("Выберите животное: ");

                    int animalChoice = int.Parse(Console.ReadLine());
                    Animal animal = null;

                    if (animalChoice == 1) animal = new Animal("Корова", "Молоко", 50, 20);
                    else if (animalChoice == 2) animal = new Animal("Курица", "Яйцо", 25, 10);
                    else
                    {
                        Console.WriteLine("Такого животного нет!");
                        break;
                    }

                    Console.Write("На какой участок разместить? ");
                    int animalPlot = int.Parse(Console.ReadLine());

                    if (game.BuyAnimal(animal, animalPlot - 1) == true)
                    {
                        Console.WriteLine("Животное успешно куплено!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось купить животное. Проверьте деньги и участок.");
                    }
                    break;

                case 3: //полив растения
                    Console.Write("Введите номер участка: ");
                    int waterPlot = int.Parse(Console.ReadLine());

                    if (game.WaterPlant(waterPlot - 1) == true)
                    {
                        Console.WriteLine("Растение полито!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось полить растение. Проверьте участок и деньги.");
                    }
                    break;

                case 4: //кормление животного
                    Console.Write("Введите номер участка: ");
                    int feedPlot = int.Parse(Console.ReadLine());

                    if (game.FeedAnimal(feedPlot - 1) == true)
                    {
                        Console.WriteLine("Животное покормлено!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось покормить животное. Проверьте участок и деньги.");
                    }
                    break;

                case 5: //сбор урожая
                    Console.Write("Введите номер участка: ");
                    int harvestPlot = int.Parse(Console.ReadLine());

                    if (game.Harvest(harvestPlot - 1) == true)
                    {
                        Console.WriteLine("Урожай собран!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Растение ещё не выросло или участок указан неправильно.");
                    }
                    break;

                case 6: //продажа продукции
                    Console.Write("Введите название продукта: ");
                    string productName = Console.ReadLine();

                    if (game.SellProduct(productName) == true)
                    {
                        Console.WriteLine("Продукция продана!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Такого продукта нет на складе.");
                    }
                    break;

                case 7: //покупка нового участка
                    Console.Write("Введите стоимость нового участка: ");
                    int plotPrice = int.Parse(Console.ReadLine());

                    if (game.BuyPlot(plotPrice) == true)
                    {
                        Console.WriteLine("Новый участок куплен!");
                        nextTurn = true;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось купить участок. Проверьте стоимость и баланс.");
                    }
                    break;

                case 9: //состояние фермы
                    game.ShowStatus();
                    break;

                case 0: //выход из игры
                    playing = false;
                    Console.WriteLine("До свидания!");
                    break;

                default:
                    Console.WriteLine("Такого действия нет!");
                    break;
            }

            if (nextTurn == true) //после успешного хода +следующий ход
            {
                game.NextTurn();
            }
        }
    }
}
