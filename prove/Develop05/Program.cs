using System;



//notes
//Goals: GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle()
//Simple goals: GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle() + _compleated + IsCompleatedString()
//Simple goals: GetReward() SetReward() GetPoints() SetPoints() GetDiscription() SetDiscription() GetTittle() SetTittle() + _compleated + IsCompleatedString()










class Program
{
    static void Main(string[] args)
    {
        // Welcome menue and while loop while loop
        // 1 = save
        // 2 = load -- this will handle its self without user input
        // 3 = quit
        // 4 = Simple Goal -- string title, string discription, int points, int reward, bool compleated
        // 5 = Eternal Goal -- string title, string discription, int points, int reward, int compleated
        // 6 = List Goal -- string title, string discription, int points, int reward, int compleated, int reps, bool finished
        // 7 = Goal event / update
        // 8 = Show current goals!

        bool whileRun = true;
        Console.Clear();
        Console.WriteLine("Welcome to the Gameafication app!");

        // Initialize Goal
        List<Goal> goals = new List<Goal>();

        // initializers to use 
        string title = "N/A";
        string discription = "N/A";
        int points = 0;
        int reward = 10;
        int compleatedInt = 0;
        bool compleatedBool = false;
        int reps = 1;
        bool finished = false;
        int pointTotal;


        while (whileRun)
        {

            pointTotal = 0;
            //Print Current points
            for (int i = 0; i < goals.Count; i++)
            {
                pointTotal += goals[i].GetPoints();
            }
            Console.Write($"\nCurrent points: {pointTotal}\n");





            //menue
            Console.WriteLine("What would you like to do?\n1 = save\n2 = load\n3 = quit\n4 = Simple Goal\n5 = Eternal Goal\n6 = List Goal\n7 = Goal event / update\n8 = Show current Goals\nPlease enter a number(1-8):");
            int choice = int.Parse(Console.ReadLine());


            //Choice selector
            if (choice == 1)//Save
            {
                Console.Write("What is the name of your .txt file (dont include '.txt'):");
                string filename = Console.ReadLine() + ".txt";

                using (StreamWriter outputFile = new StreamWriter(filename))
                {


                    for (int i = 0; i < goals.Count; i++)
                    {
                        if (goals[i].GoalType() == "Simple Goal- ")
                        {
                            //title, discription, points, reward, compleatedBool
                            SimpleGoal simpleGoal = (SimpleGoal)goals[i];

                            outputFile.WriteLine($"{goals[i].GoalType()}~{goals[i].GetTittle()}~{goals[i].GetDiscription()}~{goals[i].GetPoints()}~{goals[i].GetReward()}~{simpleGoal.GetCompleatBool()}");

                        }
                        else if (goals[i].GoalType() == "Eternal Goal- ")
                        {
                            // string title, string discription, int points, int reward, int compleated
                            EternalGoal eternalGoal = (EternalGoal)goals[i];
                            outputFile.WriteLine($"{goals[i].GoalType()}~{goals[i].GetTittle()}~{goals[i].GetDiscription()}~{goals[i].GetPoints()}~{goals[i].GetReward()}~{eternalGoal.GetCompleatInt()}");
                        }

                        else if (goals[i].GoalType() == "List Goal- ")
                        {
                            ListGoal listGoal = (ListGoal)goals[i];
                            // string title, string discription, int points, int reward, int compleated, int reps, bool finished
                            outputFile.WriteLine($"{goals[i].GoalType()}~{goals[i].GetTittle()}~{goals[i].GetDiscription()}~{goals[i].GetPoints()}~{goals[i].GetReward()}~{listGoal.GetCompleatInt()}~{listGoal.GetReps()}~{listGoal.GetFinished()}");
                        }



                        // // You can add text to the file with the WriteLine method
                        // outputFile.WriteLine("This will be the first line in the file.");

                        // // You can use the $ and include variables just like with Console.WriteLine
                        // string color = "Blue";
                        // outputFile.WriteLine($"My favorite color is {color}");
                    }
                }
            }
            else if (choice == 2)//load
            {

            }
            else if (choice == 3)//Quit*
            {
                Console.WriteLine("Thank you for using Gameafecation!");
                whileRun = false;
            }
            else if (choice == 4) //Simple Goal*
            {
                // 4 = Simple Goal: string title, string discription, int points, int reward, bool compleated) : base(title, discription, points, reward)
                Console.Clear();
                Console.WriteLine("\nYou have selected to make a: Simple Goal");
                Console.Write("\nWhat is the tittle: ");
                title = Console.ReadLine();
                Console.Write("\nWhat is the discription:");
                discription = Console.ReadLine();
                Console.Write("\nWhat is the reward:");
                reward = int.Parse(Console.ReadLine());
                points = 0;
                compleatedBool = false;

                goals.Add(new SimpleGoal(title, discription, points, reward, compleatedBool));
            }
            else if (choice == 5) // Eternal Goal*
            {
                // 5 = Eternal Goal: string title, string discription, int points, int reward, int compleated) : base(title, discription, points, reward)
                Console.Clear();
                Console.WriteLine("\nYou have selected to make a: Eternal Goal");
                Console.Write("\nWhat is the tittle: ");
                title = Console.ReadLine();
                Console.Write("\nWhat is the discription:");
                discription = Console.ReadLine();
                Console.Write("\nWhat is the reward:");
                reward = int.Parse(Console.ReadLine());
                points = 0;
                compleatedInt = 0;

                goals.Add(new EternalGoal(title, discription, points, reward, compleatedInt));





            }
            else if (choice == 6) //List Goal *
            {
                // 6 = List Goal: string title, string discription, int points, int reward, int compleated, int reps, bool finished) : base(title, discription, points, reward)
                Console.Clear();
                Console.WriteLine("\nYou have selected to make a: List Goal");
                Console.Write("\nWhat is the tittle: ");
                title = Console.ReadLine();
                Console.Write("\nWhat is the discription:");
                discription = Console.ReadLine();
                Console.Write("\nWhat is the reward:");
                reward = int.Parse(Console.ReadLine());
                points = 0;
                compleatedInt = 0;
                finished = false;
                Console.WriteLine("How many reps for this goal:");
                reps = int.Parse(Console.ReadLine());

                goals.Add(new ListGoal(title, discription, points, reward, compleatedInt, reps, finished));

            }
            else if (choice == 7) // Goal Event*
            {
                Console.Write("You have selected Goal Event!\nWhich of your goals do you wish to mark progress on:\n");
                for (int i = 0; i < goals.Count; i++)
                {
                    Console.Write($"#{i + 1}: ");
                    goals[i].IsCompleatedString();
                    Console.Write(goals[i].GetTittle());
                    Console.Write(goals[i].GetDiscription());
                    Console.WriteLine();
                }
                int select = int.Parse(Console.ReadLine()) - 1;
                Console.WriteLine("You selected:");
                Console.Write($"#{select + 1}: ");
                goals[select].IsCompleatedString();
                Console.Write(goals[select].GetTittle());
                Console.Write(goals[select].GetDiscription());
                Console.WriteLine();

                goals[select].GoalCompleat();

            }
            else if (choice == 8)// Show current Goals*
            {
                for (int i = 0; i < goals.Count; i++)
                {
                    Console.Write($"#{i + 1}: ");
                    goals[i].IsCompleatedString();
                    Console.Write(goals[i].GetTittle());
                    Console.Write(goals[i].GetDiscription());
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("That was not a choice of an int (1-8)");
            }











        }







    }
}