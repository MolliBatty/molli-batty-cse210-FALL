using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("56 Something Rd", "Somewhere City", "Tenessee", "USA");
        Address address2 = new Address("Shiny Hair st", "Pantene Town", "Albeta", "CAN");

        Customer customer1 = new Customer("Humphery Pickins", address1);
        Customer customer2 = new Customer("Justin Bieber", address2);

        Product product1 = new Product("Ramen", 101, 2.05m, 10);
        Product product2 = new Product("Bouncy Ball", 105, 5.59m, 6);
        Product product3 = new Product("Coco Puffs", 109, 2.99m, 20);
        Product product4 = new Product("Grapes", 114, 1.95m, 8);
        Product product5 = new Product("Paper Towels", 125, 4.36m, 16);

        Order order1 = new Order(customer1);
        Order order2 = new Order(customer2);

        order1.AddProduct(product2);
        order1.AddProduct(product5);
        order1.AddProduct(product4);

        order2.AddProduct(product1);
        order2.AddProduct(product3);
        order2.AddProduct(product4);
        order2.AddProduct(product1);

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShipplingLabel());
        Console.WriteLine($"${order1.GetTotalCost()}");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShipplingLabel());
        Console.WriteLine($"${order2.GetTotalCost()}");
        Console.WriteLine();
    }
}