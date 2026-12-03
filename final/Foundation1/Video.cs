public class Video
{
    List<Comments> _comment = new List<Comments>();
    string _title;
    string _author;
    int _length;

    //constructor
    public Video(string title, string author, int length)
    {
        _author = author;
        _title = title;
        _length = length;
    }

    public void AddComment(string person, string text)
    {
        // _comment = new List<Comments>();
        // int hold = _comment.Count -1;
        // _comment[hold].SetPersonText(person,text);
        _comment.Add(new Comments(person, text));
    }
    public void DisplayVideoandCommentSection()
    {
        Console.WriteLine($"Title: {_title}, Author: {_author}, Length (Min): {_length}\nComments:");

        for (int i = 0; i < _comment.Count; i++)
        {
            _comment[i].Display();
        }
    }
    public void NumComments()
    {
        Console.WriteLine($"Number of Comments:{_comment.Count}");
    }

}