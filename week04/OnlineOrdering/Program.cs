using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        // Order 1: USA Customer ($5 shipping)
        Address address1 = new Address("742 Evergreen Terrace", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Jordan Miller", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Ergonomic Mouse", "PRD-101", 29.99, 1));
        order1.AddProduct(new Product("USB-C Multiport Hub", "PRD-204", 44.50, 2));
        order1.AddProduct(new Product("Braided Charging Cable", "PRD-309", 12.00, 2));
        orders.Add(order1);

        // Order 2: International Customer ($35 shipping)
        Address address2 = new Address("18 Admiralty Way", "Lagos", "Lagos State", "Nigeria");
        Customer customer2 = new Customer("Amaka Okafor", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keycap Set", "PRD-412", 38.00, 1));
        order2.AddProduct(new Product("Desk Cable Organizer", "PRD-518", 14.50, 3));
        orders.Add(order2);

        // Display results for all orders
        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"================ ORDER {orderNumber} ================");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Price: ${order.CalculateTotalCost():F2}");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            orderNumber++;
        }
    }
}