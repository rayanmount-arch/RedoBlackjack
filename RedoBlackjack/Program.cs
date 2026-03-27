using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace Blackjack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to blackjack!");
            string inputchoice = Console.ReadLine();
            int P1 = Randomnumbergenerator();
            int P2 = Randomnumbergenerator();
            int C1 = Randomnumbergenerator();
            int C2 = Randomnumbergenerator();
            int playerSum = P1 + P2;
            int computerSum = C1 + C2;
            printcards(P1, P2, C1, C2, playerSum);
            bool doorgaan = true;
           
            

            ScenariosBlackjack(playerSum, computerSum, C2);



        }
        static void ScenariosBlackjack(int Psum, int Csum, int C2)
        {
            Console.WriteLine("1. if u wish to stand");
            Console.WriteLine("2. if u wish to hit");
            Console.Write("enter your choice.....");
            string inputchoice = Console.ReadLine();
            switch (inputchoice)
                
            {



            

                case "1":
                    Console.WriteLine($"The hidden card of the computer is {C2}");
                    Csum += C2;
                    {
                        int extrakaart = Randomnumbergenerator();

                        Console.WriteLine($"the computer decided to pull an extra card {extrakaart} -------------- The total for the computer is now {Csum}");
                        Csum += extrakaart;


                    }

                    if (Csum > 21)
                        Console.WriteLine("The computer busted u win little buddy");
                    else if (Psum > Csum)
                    {
                        Console.WriteLine("goodjob on winning i guess");
                    }
                    else if (Csum > Psum)
                    {
                        Console.WriteLine("THE COMPUTER WINS UR A NOOB!");

                    }
                    else
                    {
                        Console.WriteLine(" its a FLIPPING TIE MATE");
                    }
                    break;
                case "2":

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"The hidden card of the computer is {C2}");
                    Console.WriteLine($"the sum of the computer is {Csum}");
                    int extraplayerkaart = Randomnumbergenerator();
                    Psum += extraplayerkaart;
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($" u decided to pull an extra card ({extraplayerkaart}) the total sum is now ({Psum})");
                    Console.ResetColor();
                    Console.ReadLine();

                    if (Psum > 21)
                    {
                        Console.WriteLine(" damn son u busted and lost DUMBASS");
                    }

                    break;
                    

                case "3":
                    Console.WriteLine("Kies 1 of 2!");
                    break;
                }

            }
        
        

        static void printcards(int playershizzle1, int playershizzle2, int computershizzle1, int computershizzle2, int playersum)
        {
            int playerCard1 = Randomnumbergenerator();
            int playerCard2 = Randomnumbergenerator();
            int ComputerCard1 = Randomnumbergenerator();
            int ComputerCard2 = Randomnumbergenerator();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" U Have drawn a {playershizzle1} and a {playershizzle2}  ==============the total is {playersum} ");
            Console.ReadLine ();    
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" the Computer has drawn a {computershizzle1} and has a HIDDEN card");
            Console.ResetColor();
            

            int sumPlayer = playershizzle1 + playershizzle2;
            int sumComputer = computershizzle1 + computershizzle2;


        }
        static int Randomnumbergenerator()
        {
            Random rng = new Random();
            int randomnumber = rng.Next(1, 12);

            return randomnumber;


        }
    }
}