using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battleship
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sizeofmap = 30;
            int setshipsize = 12;

            string[,] trueMap = new string[sizeofmap, sizeofmap];
            string[,] Map = new string[sizeofmap, sizeofmap];
            string[,] trueMap_P2 = new string[sizeofmap, sizeofmap];
            string[,] Map_P2 = new string[sizeofmap, sizeofmap];
            string[,] P1Map = new string[sizeofmap, sizeofmap];
            string[,] P2Map = new string[sizeofmap, sizeofmap];
            string[] Ship = { "Carrier", "Battleship", "Cruiser", "Detroyer", "Frigate" ,"Submarine" };
            string[] ShipLetter = {"V","B","C","D","F","S" };

            int shipname = 0;
            int shipsize = setshipsize;
            int Limit = sizeofmap - shipsize;
            int CurrentLocX = 0;
            int CurrentLocY = 0;

            int totalscoreneeded = 0;
            int x = shipsize - 1;


            // total score yang di perlukan
            for (int i = 0; i < 6; i++)
            {
                totalscoreneeded += x;
                x = x - 1;
            }



            string rotation = "vertical";

            for (int i = 0; i < sizeofmap; i++)
            {
                for (int j = 0; j < sizeofmap; j++)
                {
                    trueMap[i, j] = "_ ";
                    Map[i, j] = "_ ";
                    trueMap_P2[i, j] = "_ ";
                    Map_P2[i, j] = "_ ";
                    P1Map[i, j] = "_ ";
                    P2Map[i, j] = "_ ";
                }
            }


            // For Player 1
            while (true)
            {
                bool IsMoveAllowed = true;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Player 1, Please place your " + Ship[shipname]);
                Console.WriteLine("WASD for Movement");
                Console.WriteLine("R for Rotate");
                Console.WriteLine("Enter to Place");
                Console.ForegroundColor = ConsoleColor.White;


                // Buat ngecek kalau ada kapal
                if (rotation == "horizontal")
                {
                    for (int k = CurrentLocX; k < shipsize + CurrentLocX; k++)
                    {
                        if (trueMap[CurrentLocY,  k] != "_ ")
                        {
                            IsMoveAllowed = false;
                        }
                    }
                }
                else
                {
                    for (int k = CurrentLocY; k < shipsize + CurrentLocY; k++)
                    {
                        if (trueMap[ k, CurrentLocX] != "_ ")
                        {
                            IsMoveAllowed = false;
                        }
                    }
                }


                Mapping(Map,trueMap,0,CurrentLocX,CurrentLocY,shipsize,rotation, ShipLetter[shipname], sizeofmap);


                // Buat Key Mapping
                ConsoleKey key;
                while ((key = Console.ReadKey(true).Key) != ConsoleKey.Escape)
                {
                    if (key == ConsoleKey.W)
                    {
                        if (CurrentLocY != 0)
                        {
                            CurrentLocY--;
                        }
                    }
                    if (key == ConsoleKey.S)
                    {
                        if (rotation == "vertical")
                        {
                            if (CurrentLocY != Limit)
                            {
                                CurrentLocY++;
                            }
                        }
                        else
                        {
                            if (CurrentLocY != (sizeofmap-1))
                            {
                                CurrentLocY++;
                            }
                        }
                    }
                    if (key == ConsoleKey.A)
                    {
                        if (CurrentLocX != 0)
                        {
                            CurrentLocX--;
                        }
                        
                    }
                    if (key == ConsoleKey.D)
                    {
                        if (rotation == "horizontal")
                        {
                            if (CurrentLocX != Limit)
                            {
                                CurrentLocX++;
                            }
                        }
                        else
                        {
                            if (CurrentLocX != (sizeofmap - 1))
                            {
                                CurrentLocX++;
                            }
                        }
                    }
                    if (key == ConsoleKey.R)
                    {
                        CurrentLocX = 0;
                        CurrentLocY = 0;

                        if (rotation == "vertical")
                        {
                            rotation = "horizontal";
                        }
                        else if (rotation == "horizontal")
                        {
                            rotation = "vertical";
                        }
                    }
                    if (key == ConsoleKey.Enter)
                    {
                        if (IsMoveAllowed)
                        {
                            if (rotation == "horizontal")
                            {
                                for (int k = CurrentLocX; k < shipsize + CurrentLocX; k++)
                                {
                                    trueMap[CurrentLocY, k] = ShipLetter[shipname] + " ";
                                }
                            }
                            else
                            {
                                for (int k = CurrentLocY; k < shipsize + CurrentLocY; k++)
                                {
                                    trueMap[k, CurrentLocX] = ShipLetter[shipname] + " ";
                                }
                            }

                            Limit++;
                            shipname++;
                            shipsize--;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Cannot Add, Already has a ship");
                            Console.WriteLine("press any to continue");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.ReadKey();
                        }
                    }
                    break;
                }
                if (shipname == 6)
                {
                    break;
                }
                Console.Clear();
            }

            shipname = 0;
            shipsize = setshipsize;
            Limit = sizeofmap - shipsize;
            CurrentLocX = 0;
            CurrentLocY = 0;

            Console.Clear();
            // For Player 2
            while (true)
            {
                bool IsMoveAllowed = true;

                Console.WriteLine("Player 2, Please place your " + Ship[shipname]);
                Console.WriteLine("WASD for Movement");
                Console.WriteLine("R for Rotate");
                Console.WriteLine("Enter to Place");

                if (rotation == "horizontal")
                {
                    for (int k = CurrentLocX; k < shipsize + CurrentLocX; k++)
                    {
                        if (trueMap_P2[CurrentLocY, k] != "_ ")
                        {
                            IsMoveAllowed = false;
                        }
                    }
                }
                else
                {
                    for (int k = CurrentLocY; k < shipsize + CurrentLocY; k++)
                    {
                        if (trueMap_P2[k, CurrentLocX] != "_ ")
                        {
                            IsMoveAllowed = false;
                        }
                    }
                }


                Mapping(Map_P2, trueMap_P2, 0, CurrentLocX, CurrentLocY, shipsize, rotation, ShipLetter[shipname], sizeofmap);



                ConsoleKey key;
                while ((key = Console.ReadKey(true).Key) != ConsoleKey.Escape)
                {
                    if (key == ConsoleKey.W)
                    {
                        if (CurrentLocY != 0)
                        {
                            CurrentLocY--;
                        }
                    }
                    if (key == ConsoleKey.S)
                    {
                        if (rotation == "vertical")
                        {
                            if (CurrentLocY != Limit)
                            {
                                CurrentLocY++;
                            }
                        }
                        else
                        {
                            if (CurrentLocY != (sizeofmap - 1))
                            {
                                CurrentLocY++;
                            }
                        }
                    }
                    if (key == ConsoleKey.A)
                    {
                        if (CurrentLocX != 0)
                        {
                            CurrentLocX--;
                        }

                    }
                    if (key == ConsoleKey.D)
                    {
                        if (rotation == "horizontal")
                        {
                            if (CurrentLocX != Limit)
                            {
                                CurrentLocX++;
                            }
                        }
                        else
                        {
                            if (CurrentLocX != (sizeofmap - 1))
                            {
                                CurrentLocX++;
                            }
                        }


                    }
                    if (key == ConsoleKey.R)
                    {
                        CurrentLocX = 0;
                        CurrentLocY = 0;

                        if (rotation == "vertical")
                        {
                            rotation = "horizontal";
                        }
                        else if (rotation == "horizontal")
                        {
                            rotation = "vertical";
                        }
                    }
                    if (key == ConsoleKey.Enter)
                    {
                        if (IsMoveAllowed)
                        {
                            if (rotation == "horizontal")
                            {
                                for (int k = CurrentLocX; k < shipsize + CurrentLocX; k++)
                                {
                                    trueMap_P2[CurrentLocY, k] = ShipLetter[shipname] + " ";
                                }
                            }
                            else
                            {
                                for (int k = CurrentLocY; k < shipsize + CurrentLocY; k++)
                                {
                                    trueMap_P2[k, CurrentLocX] = ShipLetter[shipname] + " ";
                                }
                            }

                            Limit++;
                            shipname++;
                            shipsize--;
                        }
                        else
                        {
                            Console.WriteLine("Cannot Add, Already has a ship");
                            Console.WriteLine("press any to continue");
                            Console.ReadKey();
                        }
                    }
                    break;
                }
                if (shipname == 6)
                {
                    break;
                }
                Console.Clear();
            }
            Console.Clear();



            int playerturn = 1;
            string mapcondition = "none";
            int p1point = 0;
            int p2point = 0;

            Console.WriteLine("Player 1");
            Console.WriteLine("Please select a grid to attack");
            CombatMapping(P1Map, trueMap_P2, CurrentLocX, CurrentLocY, "Move", sizeofmap);


            while (true)
            {
                mapcondition = "hit";
                if (playerturn == 1)
                {
                    ConsoleKey key;
                    while ((key = Console.ReadKey(true).Key) != ConsoleKey.Escape)
                    {
                        Console.Clear();
                        Console.WriteLine("Player 1");
                        Console.WriteLine("Please select a grid to attack");

                        if (key == ConsoleKey.W)
                        {
                            if (CurrentLocY != 0)
                            {
                                CurrentLocY--;
                            }
                        }
                        if (key == ConsoleKey.S)
                        {

                            if (CurrentLocY != (sizeofmap - 1))
                            {
                                CurrentLocY++;
                            }

                        }
                        if (key == ConsoleKey.A)
                        {
                            if (CurrentLocX != 0)
                            {
                                CurrentLocX--;
                            }

                        }
                        if (key == ConsoleKey.D)
                        {
                            if (CurrentLocX != (sizeofmap - 1))
                            {
                                CurrentLocX++;
                            }
                        }

                        CombatMapping(P1Map, trueMap_P2, CurrentLocX, CurrentLocY, "Move", sizeofmap);
                        
                        if (key == ConsoleKey.Enter)
                        {
                            if (trueMap_P2[CurrentLocY, CurrentLocX] != "_ ")
                            {
                                P1Map[CurrentLocY, CurrentLocX] = "O ";
                                mapcondition = "hit";
                            }
                            else
                            {
                                P1Map[CurrentLocY, CurrentLocX] = "X ";
                                mapcondition = "miss";
                                Console.WriteLine("you missed");
                                Console.WriteLine("...");
                            }
                            break;
                        }

                        // ngecek point
                        int check = 0;
                        for (int i = 0; i < sizeofmap; i++)
                        {
                            for (int j = 0; j < sizeofmap; j++)
                            {
                                if (P1Map[i, j] == "O ")
                                {
                                    check++;
                                }
                            }
                        }
                        if (check == totalscoreneeded)
                        {

                            break;
                        }

                    }
                    if (mapcondition == "hit")
                    {
                        playerturn = 1;
                    }
                    else
                    {
                        playerturn = 2;
                    }
                }
                else // Player 2
                {
                    ConsoleKey key;
                    while ((key = Console.ReadKey(true).Key) != ConsoleKey.Escape)
                    {
                        Console.Clear();
                        Console.WriteLine("Player 2");
                        Console.WriteLine("Please select a grid to attack");

                        if (key == ConsoleKey.W)
                        {
                            if (CurrentLocY != 0)
                            {
                                CurrentLocY--;
                            }
                        }
                        if (key == ConsoleKey.S)
                        {

                            if (CurrentLocY != (sizeofmap - 1))
                            {
                                CurrentLocY++;
                            }

                        }
                        if (key == ConsoleKey.A)
                        {
                            if (CurrentLocX != 0)
                            {
                                CurrentLocX--;
                            }

                        }
                        if (key == ConsoleKey.D)
                        {
                            if (CurrentLocX != (sizeofmap - 1))
                            {
                                CurrentLocX++;
                            }
                        }

                        CombatMapping(P2Map, trueMap, CurrentLocX, CurrentLocY, "Move", sizeofmap);

                        if (key == ConsoleKey.Enter)
                        {
                            if (trueMap[CurrentLocY, CurrentLocX] != "_ ")
                            {
                                P2Map[CurrentLocY, CurrentLocX] = "O ";
                                mapcondition = "hit";
                            }
                            else
                            {
                                P2Map[CurrentLocY, CurrentLocX] = "X ";
                                mapcondition = "miss";
                                Console.WriteLine("you missed");
                                Console.WriteLine("...");
                            }
                            break;
                        }

                        // ngecek point
                        int check = 0;
                        for (int i = 0; i < sizeofmap; i++)
                        {
                            for (int j = 0; j < sizeofmap; j++)
                            {
                                if (P2Map[i, j] == "O ")
                                {
                                    check++;
                                }
                            }
                        }
                        if (check == totalscoreneeded)
                        {
                            break;
                        }
                    }
                    if (mapcondition == "hit")
                    {
                        playerturn = 2;
                    }
                    else
                    {
                        playerturn = 1;
                    }

                    

                }

                p1point = 0;
                p2point = 0;

                // check semua map
                for (int i = 0; i < sizeofmap; i++)
                {
                    for (int j = 0; j < sizeofmap; j++)
                    {
                        if (P1Map[i, j] == "O ")
                        {
                            p1point++;
                        }
                    }
                }

                for (int i = 0; i < sizeofmap; i++)
                {
                    for (int j = 0; j < sizeofmap; j++)
                    {
                        if (P2Map[i, j] == "O ")
                        {
                            p2point++;
                        }
                    }
                }

                if (p1point == totalscoreneeded)
                {
                    Console.Clear();
                    Console.WriteLine("Congratulations");
                    Console.WriteLine("You have sunk all of player 2's ships");
                    Console.ReadKey();
                    break;
                }
                if (p2point == totalscoreneeded)
                {
                    Console.Clear();
                    Console.WriteLine("Congratulations");
                    Console.WriteLine("You have sunk all of player 1's ships");
                    Console.ReadKey();
                    break;
                }
            }
        }

        static void Mapping(string[,] Map, string[,] trueMap, int condition, int posX, int posY,int shipsize, string rotation,string letter, int sizeofmap)
        {
            // Transfer data map asli ke map display
            for (int i = 0; i < sizeofmap; i++)
            {
                for (int j = 0; j < sizeofmap; j++)
                {
                    Map[i, j] = trueMap[i,j];
                }
            }

            // print kapal
            if (rotation == "horizontal")
            {
                for (int k = posX; k < shipsize + posX; k++)
                {
                    Map[posY, k] = letter+" ";
                }
            }
            else
            {
                for (int k = posY; k < shipsize + posY; k++)
                {
                    Map[k, posX] = letter+" ";
                }
            }


            for (int i = 0; i < sizeofmap; i++)
            {
                for (int j = 0; j < sizeofmap; j++)
                {
                    Console.Write(Map[i, j]);
                }
                Console.WriteLine();
            }
        }

        static void CombatMapping(string[,] Map, string[,] trueMap, int posX, int posY, string condition, int sizeofmap)
        {

            string[,] Display = new string[sizeofmap, sizeofmap];

            for (int i = 0; i < sizeofmap; i++)
            {
                for (int j = 0; j < sizeofmap; j++)
                {
                    Display[i, j] = Map[i, j];
                }
            }

            if (condition == "Move")
            {
                Display[posY, posX] = "+ ";
            }

            for (int i = 0; i < sizeofmap; i++)
            {
                for (int j = 0; j < sizeofmap; j++)
                {
                    Console.Write(Display[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
}