
public class Comments
{
    private string _person;
    private string _text;

    public Comments(string person, string text)
    {
        _person = person;
        _text = text;
    }

    public void Display()
    {
        Console.WriteLine($"{_person}: {_text}");
    }
    public void SetPersonText(string person, string text)
    {
        _person = person;
        _text = text;

    }
}