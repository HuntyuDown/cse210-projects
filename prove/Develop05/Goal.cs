
//Parent Class


//GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()
public class Goal
{
    //fealds
    protected string _tittle;
    protected string _discription;
    protected int _points = 0;
    protected int _reward = 100;

    //constructor
    public Goal(string title, string discription, int points, int reward)
    {
        _tittle = title;
        _discription = discription;
        _points = points;
        _reward = reward;
    }

    //methods

    //Geter and setter for reward, set points if goal was achived, set reward amount, get point totals

    public void SetTittle()
    {
        Console.Write("What is the goals tittle: ");
        _tittle = Console.ReadLine();
    }

    public string GetTittle()
    {
        return _tittle;
    }

    public void SetDiscription()
    {
         Console.Write("What is the goals discription: ");
        _discription = Console.ReadLine();
    }
    public string GetDiscription()
    {
    
        return _discription;
    }

    public virtual void GoalCompleat()
    {
        // this will be modifyed in eternal and list Goal child classes
        _points += _reward;
    }
    public int GetPoints()
    {
        // this is an int to be added by the main class later
        return _points;
    }

    public void SetReward()
    {
        Console.Write("How big do you want the reward to be (int): ");
        _reward = int.Parse(Console.ReadLine());
    }

    public int GetReward()
    {
        return _reward;
    }

    public virtual void IsCompleatedString()
    {
    // this will hold fealds not yet initialized.   
        
    }
    public virtual string GoalType()
    {
        return "N/A ";
    }


}

//GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()
