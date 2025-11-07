using System;
using System.Linq.Expressions;

public class DarkHallway
{
    private static int goBackCount;
    private static int goForwardCount;
    public static void d_hallway_init()
    {
        Console.WriteLine("You have entered the DARK HALLWAY...");
        Console.WriteLine("You look around and see nothing.");
        goBackCount = 5; //times to go back before getting lost
        goForwardCount = 2; //before interacting with objects
        d_hallway_ask();      
    }

    public static void d_hallway_ask()
    {
        Console.WriteLine("Do you GO BACK or GO FORWARD? ");
        string nav = Console.ReadLine().ToLower();
        d_hallway_nav(nav);
    }

    public static void d_hallway_nav(string n)
    {
        if (goForwardCount > 0)
        {
            if (n.Contains("back"))
            {
                if (goBackCount == 0) //when lost
                {
                    Console.WriteLine("Uh oh... You are officially lost forever.");
                    Console.WriteLine("You DIE a sad lonely death from starvation...");
                    Console.WriteLine("(I guess you can't eat dirt to survive)...");
                    Program.setIsDead(true);
                }
                goBackCount--;
                Console.WriteLine("There's nothing to go back to....");
                d_hallway_ask();
            }
            else if (n.Contains("forward"))
            {
                goForwardCount--;
                Console.WriteLine("There's nothing forward....its too dark");
                d_hallway_ask();
            }
            else
            {
                bad_input("Type in a direction...", d_hallway_ask);
            }
        }
        else
        {
            Console.WriteLine("You walk and trip on an 'object'");
            flashlight();
        }
    }

    private static void flashlight()
    {
        Console.WriteLine("What do you do?");
        string pickUp = Console.ReadLine().ToLower();
        if (pickUp.Contains("pick") || pickUp.Contains("up") || pickUp.Contains("look") || pickUp.Contains("object") || pickUp.Contains("use"))
        {
            flash_choice();
        }
        else
        {
            Console.WriteLine("Ig you leave the 'object' alone....");
            Console.WriteLine("But I think you might want to do something with it next time tho...");
            d_hallway_ask();
        }
    }

    private static void flash_choice()
    {
        Console.WriteLine("Congrats! You found a 'flashlight'");
        Console.WriteLine("What do you do?");
        string choice = Console.ReadLine().ToLower();

        if ((choice.Contains("use")) || (choice.Contains("on")))
        {
            Console.WriteLine("You turn on the flashlight..");
            Console.WriteLine("Now you see a path leading out!");
            yOn();
        }
        else
        {
            bad_input("You did nothing notable with the flashlight.", flash_choice);
        }
    }

    private static void yOn()
    {
        Console.WriteLine("Do you FOLLOW the path? yes or no");
        string yn = Console.ReadLine().ToLower();
        if (yn.Contains("ye") || yn.Contains("y"))
        {
            Console.WriteLine("You follow the path");
            Console.WriteLine("You see light in the distance...");
            Outside.outside_init();

        }
        else if (yn.Contains("no") || yn.Contains("n"))
        {
            Console.WriteLine("You proceed to walk around lost....");
            Console.WriteLine("Suddenly you recieve a mystical vision that you should in fact follow the path.");
            Console.WriteLine("You decide that you don't want to die in a random hallway and");
            Console.WriteLine("you follow the path");
            Outside.outside_init();
        }
        else
        {
            bad_input("Yes or no?", yOn);
        }
    }
    
    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
    
}