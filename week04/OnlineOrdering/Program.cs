using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Address address1 = new Address("123 Main Street", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Alice Johnson", address1);

        Address address2 = new Address("45 Queen Street", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Bob Smith", address2);

        Product product1 = new Product("Laptop", "P1001", 799.99, 1);
        Product product2 = new Product("Mouse", "P1002", 25.00, 2);
        Product product3 = new Product("Keyboard", "P1003", 49.99, 1);

        Product product4 = new Product("Phone Case", "P2001", 15.75, 3);
        Product product5 = new Product("Charger", "P2002", 18.50, 1);
        Product product6 = new Product("Headphones", "P2003", 89.95, 1);

        Order order1 = new Order(customer1);
        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order1.AddProduct(product3);

        Order order2 = new Order(customer2);
        order2.AddProduct(product4);
        order2.AddProduct(product5);
        order2.AddProduct(product6);

        List<Order> orders = new List<Order>();
        orders.Add(order1);
        orders.Add(order2);

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalCost():0.00}");
            Console.WriteLine();
        }
    }
}
