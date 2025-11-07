using System;

public class Elevator
{
    //need a room state
    public static (bool talked, int times) Migueled = (false, 0);


    public enum Floors
    {
    THIRD = 2,
    LOBBY = 1,
    BASEMENT = 0,
    }

    //public static Boolean isDown = false;
    public static Floors floor; //curr floor
    public static void elevator_init(Floors floored)
    {
        floor = floored;
        Console.WriteLine("*ding* the elevator doors open and you walk in");
        Console.WriteLine("");
        Console.WriteLine("You are now on the ELEVATOR");
        Console.WriteLine("");

        if (!(Migueled.talked))
        {
            Console.WriteLine("You see your childhood bestie 'Miguel' with a group of people and an ELEVATOR console with a 'lobby button', a 'basement button' and '3rd floor button'");
            Console.WriteLine("");
            Console.WriteLine("Do you, TALK to Miguel, press the LOBBY button, press the BASEMENT button or press the THIRD FLOOR ?");
            String talk = Console.ReadLine().ToLower();
            elevator_nav(talk);
        }
        else
        {
            Console.WriteLine("");
            Console.WriteLine("Do you, press the LOBBY button, press the BASEMENT button or press the THIRD FLOOR button?");
            String talk = Console.ReadLine().ToLower();
            elevator_nav(talk);
        }
    }

    public static void button_press(){
        Console.WriteLine("");
        Console.WriteLine("Do you now press the LOBBY button, press the BASEMENT button or press the THIRD FLOOR button?");
        String talk = Console.ReadLine().ToLower();
        elevator_nav(talk);
    }
    
    /*public static Boolean isDown(string s){
        if (string.IsNullOrEmpty(s)) return false;
        s = s.ToLower();

        Floors target;
        if (s == "lobby") target = Floors.LOBBY;
        else if (s == "basement") target = Floors.BASEMENT;
        else if (s == "third") target = Floors.THIRD;
        else return false;

        // moving down if current floor numeric value is greater than target
        return ((int)floor) > ((int)target);
    }*/

    public static void elevator_nav(string s)
    {
        switch (s)
        {
            case "talk":
                Miguel();
                break;
            case "lobby":
                if (floor != Floors.LOBBY && (Migueled.talked == false || Migueled.times != 0))
                {
                    elevator_string(floor, Floors.LOBBY);
                    floor = Floors.LOBBY;
                    Lobby.lobby_init();
                }
                else if (floor != Floors.LOBBY && Migueled.talked == true && Migueled.times == 0)
                {
                    Console.WriteLine("");
                    Console.WriteLine("*ding* g o i n g  d o w n");
                    Console.WriteLine("*ding* [ l o b b y ]");
                    Console.WriteLine("*ding* g o i n g  d o w n");
                    Console.WriteLine("*ding* [ b a s e m e n t ]");
                    Console.WriteLine("");
                    Console.WriteLine("Oh no! You were so distracted talking to Miguel that you missed getting off at the lobby!");
                    Migueled.times = 1;
                    floor = Floors.BASEMENT;
                    
                    Basement.basement_init();
                }
                else
                {
                    Console.WriteLine("Silly goose you're already in the lobby!!, try again");
                    elevator_init(floor);
                }
                break;
            case "basement":
                if (floor != Floors.BASEMENT)
                {
                    elevator_string(floor, Floors.BASEMENT);
                    floor = Floors.BASEMENT;
                    Basement.basement_init();
                }
                else
                {
                    Console.WriteLine("Silly goose you're already on the basement!!, try again");
                    elevator_init(floor);
                }
                break;
            case "third floor":
                if (floor != Floors.THIRD)
                {
                    elevator_string(floor, Floors.THIRD);
                    floor = Floors.THIRD;
                    Hallway.hallway_init();
                }
                else
                {
                    Console.WriteLine("Silly goose you're already on the 3rd floor!!, try again");
                    elevator_init(floor);
                }
                break;
            default:
                bad_input("Did not understand, Try Again", () => elevator_init(floor));
                break;
        }
    }

    private static void Miguel()
    {
        Console.WriteLine("");
        Console.WriteLine("You havent seen childhood bestie 'Miguel' since the 3rd grade, but here he is");
        if (Program.isStinky)
        {
            Console.WriteLine("You try and say hi to Miguel but he pretends to not know you...Embarassing");
            Console.WriteLine("As you walk in everyone plugs their noses, no one wants to be around you stinky");
            button_press();
        }
        else
        {
            Migueled.talked = true;
            Console.WriteLine("You say hi and he says hi back reigniting your long lost freindship");
            button_press();
        }
    }

    private static void elevator_string(Floors cfl, Floors dest){ //params: current floor, destination floor
        if (cfl == Floors.THIRD && dest == Floors.LOBBY) // down to lobby
        {
            Console.WriteLine("");
            Console.WriteLine("*ding* g o i n g  d o w n");
            Console.WriteLine("*ding* [ l o b b y ]");
        }
        else if ((cfl == Floors.LOBBY || cfl == Floors.THIRD) && dest == Floors.BASEMENT) // down to basement
        {
            Console.WriteLine("");
            Console.WriteLine("*ding* g o i n g  d o w n");
            Console.WriteLine("*ding* [ b a s e m e n t ]");
        }
        else if ((cfl == Floors.LOBBY || cfl == Floors.BASEMENT) && dest == Floors.THIRD) //  up to 3rd floor
        {
            Console.WriteLine("");
            Console.WriteLine("*ding* g o i n g  u p");
            Console.WriteLine("*ding* [ 3 r d  f l o o r ]");
        }
        else if (cfl == Floors.BASEMENT && dest == Floors.LOBBY) // up to lobby
        {
            Console.WriteLine("");
            Console.WriteLine("*ding* g o i n g  u p");
            Console.WriteLine("*ding* [ l o b b y ]");
        }
    }

    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}
