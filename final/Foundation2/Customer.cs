public class Customer
{
    // usefull feilds
    private string _name;
    private string _address;
    private bool _isUSA;

    //repetitave for the project feilds
    string _street;
    string _city;
    string _state;
    string _country;





    // constructor
    public Customer(string name, string street, string city, string state, string country)
    {
        _name = name;
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }



    public void SetName(string name)
    {
        _name = name;
    }

    public void SetDecodeAdress()
    {
        Address addy = new Address(_street, _city, _state, _country);
        _address = addy.GetAddress();
        _isUSA = addy.isUSA();
    }

    public bool isUSA()
    {
        return _isUSA;
    }
    public string CustomerName()
    {
        return _name;
    }

    public string CustomerAddress()
    {
        return _address;
    }

}