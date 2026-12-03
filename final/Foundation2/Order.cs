public class Order
{

    private Customer _customer;
    private float _totalCost; //The total price is calculated as the sum of the total cost of each product plus a one-time shipping cost.
    private string _pLable; //A packing label should list the name and product id of each product in the order.
    private string _sLable; //A shipping label should list the name and address of the customer
    private bool _isUSA;


    public void SetTotalCost(List<Product> products)
    {
        float price = 0;
        for (int i = 0; i < products.Count; i++)
        {
            price += products[i].GetProducttotal();
        }
        if (_isUSA == false)
        {
            price += 35; // If not USA $35 shiping
        }
        else
        {
            price += 5; //If USA $5 shiping
        }
        _totalCost = price;
    }





    public void SetProductLable(List<Product> products)
    {
        string productLable = "";

        for (int i = 0; i < products.Count; i++)
        {
            productLable += products[i].GetProductName() + " (ID):" + products[i].GetProductID() + "\n";
        }
        _pLable = productLable;
    }

    public void DesignateCustomer(string name, string street, string city, string state, string country)
    {

        _customer = new Customer(name, street, city, state, country);
        _customer.SetDecodeAdress();
        _sLable = "Shiping to: " + _customer.CustomerName() + " \n" + "Address: " + _customer.CustomerAddress();
        _isUSA = _customer.isUSA();
    }

    public void DisplayOrderData()
    {
        Console.WriteLine($"Shiping Lable:\n{_sLable}");
        Console.WriteLine($"\nProduct Lable:\n{_pLable}");
        Console.WriteLine($"Total Cost: ${_totalCost}");

    }


}