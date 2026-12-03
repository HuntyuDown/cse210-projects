public class Product
{
    private string _name;
    private int _id;
    private float _price;
    private int _quantity;

    public Product(string pName, int pID, float price, int quantity)
    {
        _name = pName;
        _id = pID;
        _price = price;
        _quantity = quantity;
    }

    public string GetProductName()
    {
        return _name;
    }
    public int GetProductID()
    {
        return _id;
    }
    public float GetProducttotal()
    {
        float total = _price * _quantity;
        return total;
    }


}