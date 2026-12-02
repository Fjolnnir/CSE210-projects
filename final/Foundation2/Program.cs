using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();
        SeedDefaultOrders(orders);

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n=== PRODUCT ORDERING SYSTEM ===");
            Console.WriteLine("1. View All Orders (Labels & Totals)");
            Console.WriteLine("2. Create a New Order");
            Console.WriteLine("3. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    DisplayAllOrders(orders);
                    break;
                case "2":
                    Order newOrder = CreateNewOrder();
                    orders.Add(newOrder);
                    Console.WriteLine("\nOrder added successfully!");
                    break;
                case "3":
                    isRunning = false;
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter 1, 2, or 3.");
                    break;
            }
        }
    }

    private static void SeedDefaultOrders(List<Order> orders)
    {
        // Order 1: Domestic Customer (USA)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Homer Simpson", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "KB-101", 89.99, 1));
        order1.AddProduct(new Product("USB-C Braided Cable", "CB-204", 12.50, 2));
        order1.AddProduct(new Product("Ergonomic Mouse Pad", "MP-309", 15.00, 1));

        // Order 2: International Customer (Outside USA)
        Address address2 = new Address("221B Baker Street", "London", "Greater London", "United Kingdom");
        Customer customer2 = new Customer("Sherlock Holmes", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Magnifying Glass", "MG-007", 24.00, 1));
        order2.AddProduct(new Product("Leather Field Notebook", "NB-412", 14.50, 3));

        orders.Add(order1);
        orders.Add(order2);
    }

    private static Order CreateNewOrder()
    {
        Console.Write("Enter customer name: ");
        string customerName = Console.ReadLine();

        Console.Write("Enter street address: ");
        string street = Console.ReadLine();

        Console.Write("Enter city: ");
        string city = Console.ReadLine();

        Console.Write("Enter state/province: ");
        string stateOrProvince = Console.ReadLine();

        Console.Write("Enter country: ");
        string country = Console.ReadLine();

        Address address = new Address(street, city, stateOrProvince, country);
        Customer customer = new Customer(customerName, address);
        Order order = new Order(customer);

        bool addingProducts = true;
        while (addingProducts)
        {
            Console.Write("\nEnter product name: ");
            string productName = Console.ReadLine();

            Console.Write("Enter product ID: ");
            string productId = Console.ReadLine();

            Console.Write("Enter price per unit: ");
            double pricePerUnit = double.Parse(Console.ReadLine());

            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            order.AddProduct(new Product(productName, productId, pricePerUnit, quantity));

            Console.Write("Add another product to this order? (y/n): ");
            string response = Console.ReadLine().Trim().ToLower();
            addingProducts = (response == "y" || response == "yes");
        }

        return order;
    }

    private static void DisplayAllOrders(List<Order> orders)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            Console.WriteLine($"--- ORDER #{i + 1} ---");
            Console.WriteLine(orders[i].GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(orders[i].GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Order Price: ${orders[i].CalculateTotalCost():F2}\n");
        }
    }
}