using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {

        // Initialize Orders
        List<Order> orders = new List<Order>();
        orders.Add(new Order());

        // Creat assosiated parts list for orders
        List<Product> p1 = new List<Product>();
        p1.Add(new Product("Bolts", 5010, 1.05F, 200));
        p1.Add(new Product("Nuts", 5011, 0.5F, 200));

        // Designate Customer
        orders[0].DesignateCustomer("Emily", "University drive", "Rexburg", "ID", "USA");
        // Set Product lable
        orders[0].SetProductLable(p1);
        // Set total cost
        orders[0].SetTotalCost(p1);
        //Display
        orders[0].DisplayOrderData();

        Console.Write("\n\n");

        // second simmiler order
        orders.Add(new Order());
        List<Product> p2 = new List<Product>();
        p2.Add(new Product("Magic Dust", 9092, 2.50F, 300));
        p2.Add(new Product("Axe Heads", 3011, 4F, 20));
        p2.Add(new Product("swords", 4011, 10F, 5));

        orders[1].DesignateCustomer("Joshua", "mage str", "tower city", "river provence", "Majic Empire");
        // Set Product lable
        orders[1].SetProductLable(p2);
        // Set total cost
        orders[1].SetTotalCost(p2);
        //Display
        orders[1].DisplayOrderData();


    }
}