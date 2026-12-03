using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        List<Video> vids = new List<Video>();
        vids.Add(new Video("Lemon Bench mark", "Joshua Scott", 15));
        vids[0].AddComment("James", "So I need 15 lemons to do dammage...");
        vids[0].AddComment("Jef", "How many to build a tazor???");
        vids[0].AddComment("Nathan", "So your the reson there wernt any at the store!!!");
        vids[0].DisplayVideoandCommentSection();
        vids[0].NumComments();

        Console.WriteLine();


        vids.Add(new Video("How much water can I drink befor peeing my pants???", "Adam Crazy", 65));
        vids[1].AddComment("James", "So... Your not supposed to drink bath water...");
        vids[1].AddComment("Jef", "Bro, how did you forget the bath toster!!!");
        vids[1].AddComment("Nathan", "I rely didnt need to see that :O ");
        vids[1].AddComment("Adds Ink", "You should buy our water next time!!!");
        vids[1].DisplayVideoandCommentSection();
        vids[1].NumComments();
        Console.WriteLine();

        vids.Add(new Video("Which brain rot is better dank meams or 67", "Your Mom", 20));
        vids[2].AddComment("James", "imagin getting rick rolled 3 times in one video...");
        vids[2].AddComment("Jef", "Brugh im a smooth brain now");
        vids[2].AddComment("Nathan", "Why are you guys always in the same comments section as me?");
        vids[2].DisplayVideoandCommentSection();
        vids[2].NumComments();
        Console.WriteLine();



    }
}