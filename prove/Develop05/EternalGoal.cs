//inharets:
//GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()

public class EternalGoal : Goal
{
    //feald
    private int _compleated = 0;
    //constructor
    public EternalGoal(string title, string discription, int points, int reward, int compleated) : base(title, discription, points, reward)
    {
        _tittle = title;
        _discription = discription;
        _points = points;
        _reward = reward;
        _compleated = compleated;

    }

    public override void IsCompleatedString()
    {
        Console.Write($"[{_compleated}]");
    }

    // compleation update
    public override void GoalCompleat()
    {
        base.GoalCompleat();
        _compleated += 1;
        Console.WriteLine("Good Job! Keep on the path of your eternal jurny!!!");
        Console.WriteLine($"Youg got {_reward} pints!");
    }
    public override string GoalType()
    {
        return "Eternal Goal- ";
    }
    public int GetCompleatInt()
    {
        return _compleated;
    }



}