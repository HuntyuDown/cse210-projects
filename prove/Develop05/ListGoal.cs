//inharets:
//GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()

public class ListGoal : Goal
{
    //feald
    private int _compleated = 0;
    private int _reps = 0;
    private bool _finished;

    // big reward will be 3x the regulare completion reward.



    //constructor
    public ListGoal(string title, string discription, int points, int reward, int compleated, int reps, bool finished) : base(title, discription, points, reward)
    {
        _tittle = title;
        _discription = discription;
        _points = points;
        _reward = reward;
        _compleated = compleated;
        _reps = reps;
        _finished = finished;

    }

    public override void IsCompleatedString()
    {
        if (_compleated / _reps < 1)
        {
            Console.Write($"[{_compleated}/{_reps}]");
        }
        else if (_compleated / _reps == 1)
        {
            Console.Write("[x] ");
        }

    }

    // compleation update
    public override void GoalCompleat()
    {
        if (_compleated / _reps < 1)
        {
            if (_finished == false)
            {
                base.GoalCompleat();
                _compleated += 1;
                Console.WriteLine("Good Job! Keep on that habit!!!");
                Console.WriteLine($"Youg got {_reward} pints!");
            }
        }
        else if (_compleated / _reps == 1)
        {
            if (_finished == false)
            {
                Console.WriteLine("Good Job! You did it!!!");
                _points += _reward * 3;
                _finished = true;
            }
            
            else if (_finished == true)
            {
                Console.WriteLine("You already finished this goal!!!");
            }



        }




    }
    public override string GoalType()
    {
        return "List Goal- ";
    }

    public int GetCompleatInt()
    {
        return _compleated;
    }

    public int GetReps()
    {
        return _reps;
    }
    public bool GetFinished()
    {
        return _finished;
    }


}