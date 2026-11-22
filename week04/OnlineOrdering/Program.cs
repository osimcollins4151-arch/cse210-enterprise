using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Address usaAddress = new Address("123 Maple Street", "Springfield", "IL", "USA");
        Customer usaCustomer = new Customer("Morgan Lee", usaAddress);
        Order usaOrder = new Order(usaCustomer);
        usaOrder.AddProduct(new Product("Wireless Mouse", "WM-204", 24.99m, 2));
        usaOrder.AddProduct(new Product("Notebook", "NB-118", 4.50m, 3));
        usaOrder.AddProduct(new Product("Desk Lamp", "DL-330", 32.00m, 1));

        Address canadaAddress = new Address("45 Cedar Avenue", "Toronto", "Ontario", "Canada");
        Customer canadaCustomer = new Customer("Jamie Chen", canadaAddress);
        Order canadaOrder = new Order(canadaCustomer);
        canadaOrder.AddProduct(new Product("Water Bottle", "WB-512", 18.00m, 2));
        canadaOrder.AddProduct(new Product("Travel Mug", "TM-090", 14.75m, 1));
        canadaOrder.AddProduct(new Product("Backpack", "BP-701", 49.95m, 1));

        List<Order> orders = new List<Order> { usaOrder, canadaOrder };

        foreach (Order order in orders)
        {
            Console.WriteLine("Packing Label:");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine("Shipping Label:");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: {order.GetTotalCost().ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            Console.WriteLine();
        }
    }
}
