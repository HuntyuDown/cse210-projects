using System.Runtime.CompilerServices;
//inharets:
//GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()
public class SimpleGoal : Goal
{
    //feald
    private bool _compleated = false;
    //constructor
    public SimpleGoal(string tittle, string discription, int points, int reward, bool compleated) : base(tittle, discription, points, reward)
    {
        _tittle = tittle;
        _discription = discription;
        _points = points;
        _reward = reward;
        _compleated = compleated;

    }

    public override void IsCompleatedString()
    {
        if (_compleated == false)
        {
            Console.Write("[] ");
        }
        else if (_compleated == true)
            {
                Console.Write("[x] ");
            }
        
    }

    // compleation update
    public override void GoalCompleat()
    {
        if (_compleated == false)
        {
            _points = _reward;
            _compleated = true;
            Console.WriteLine("Congratulations on compleating this goal!\n Pat yourself on the back and keep grinding!!!");
            Console.WriteLine($"Youg got {_reward} pints!");
        }
        else if (_compleated == true)
        {
            Console.WriteLine("You already compeated this goal!");
        }
    }
    public override string GoalType()
    {
        return"Simple Goal- ";
    }

    public bool GetCompleatBool()
    {
        return _compleated;
    }




}