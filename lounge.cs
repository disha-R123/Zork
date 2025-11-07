using System;

public class Lounge
{
    public static void lounge_init()
    {
        Console.WriteLine("");
        Console.WriteLine("You are now in the LOUNGE");
        if (!Program.isStinky)
        {
            LoungeClean.lounge1_init();
        }
        else{
            LoungeStink.lounge2_init();
        }
    }

}