using System;

//no death
public class Outside
{
    public static void outside_init()
    {
        Console.WriteLine("");
        Console.WriteLine("*chirp* *chirp* Its a beatiful sunny day outside");
        Console.WriteLine("Behind you is the Easton Hall dorm building in front is a forest");
        Console.WriteLine("Congrats you managed to escape that evil dorm!!!");
        Random rnd = new Random();
        int num = rnd.Next(0, 10);
        if (num < 4)
        {
            Console.WriteLine("I can't believe you mangaged to avoid all those dangers....");
            Console.WriteLine("You decide to lie down in a patch infront of you after your stressfull journey");
            Console.WriteLine("You proceed to take a nap for a very long time...");
            Console.WriteLine("---------------Game Over----------------------");
        }
        else
        {
            Console.WriteLine("Oh wait where are those clouds coming from???");
            Console.WriteLine("*bchhchch boom* Lighting just struck your EASTON HALL");
            Console.WriteLine("The building is on fire now... I guess you have no home to return to anymore");
            Console.WriteLine("You watch in silence as you see your home for the past 3 months burn to the ground.....");
            Console.WriteLine("--------------------Game Over----------------------");
        }
    }
}