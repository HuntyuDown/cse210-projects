public class Address
{
    string _street;
    string _city;
    string _state;
    string _Country;


    //cosntructor
    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _Country = country;
    }


    public string GetAddress()
    {
        return _street + ", " + _city + ", " + _state + ", " + _Country;
    }
    public bool isUSA()
    {
        if (_Country == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}