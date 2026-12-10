
using System.Data.Common;
using System.Threading;

namespace SpaceFighter
{
    internal class Program
    {
        
        static int row = Console.WindowHeight - 2;
        static int column = Console.WindowWidth - 1;
        static char[,] space = new char[row, column];
        static char[,] prevSpace = new char[row, column];
        static char[] ship = new char[column];
        static char[] prevShip = new char[column];
        static Random r = new Random();
        static void PrintSpace()
        {
            for (int i = 0; i < space.GetLength(0); i++)
            {
                for (int j = 0; j < space.GetLength(1); j++)
                {
                    if (space[i,j] != prevSpace[i,j])
                    {
                        Console.SetCursorPosition(j, i);
                        Console.Write(space[i,j]);
                        prevSpace[i, j] = space[i, j];
                    }
                }
            }
        }
        static void PrintBoard()
        {
            for (int i = ship.Length - 1; i >= 0; i--)
            {
                    if (ship[i] != prevShip[i])
                    {
                        Console.SetCursorPosition(i, Console.WindowHeight-1);
                        Console.Write(ship[i]);
                        prevShip[i] = ship[i];
                    }
            }
            
        }
        static int EnemySpawn(int timer)
        {
            if (timer == 150) {
                for (int i = space.GetLength(0)-1; i > 0 ; i--)
                {
                    for (int j = space.GetLength(1)-1; j > 0; j--)
                    {
                        space[i, j] = space[i - 1, j];
                        space[i - 1, j] = ' ';
                    }
                }
                int prob = 4;
                for (int j = 0; j < space.GetLength(1); j++)
                {
                    int velszam = r.Next(0, 100);
                    if (velszam < prob)
                    {
                        space[0, j] = 'V';
                    }
                    else { space[0, j] = ' '; }
                }
                timer = 0;
            }
                return timer;
        }


        
        static void Main(string[] args)
        {
            int gametimer = 0;
            Console.CursorVisible = false;
            int status = column / 2;
            int teszt = 0;
            do
            {

                for (int i = 0; i < column; i++)
                {
                    ship[i] = ' ';
                }
                ship[status] = 'A';
                while (Console.KeyAvailable)
                {
                    ConsoleKey keys = Console.ReadKey(true).Key;

                    if (keys == ConsoleKey.LeftArrow &&
                        status > 0)
                        status--;

                    if (keys == ConsoleKey.RightArrow &&
                        status < column - 1)
                        status++;
                }
                gametimer = EnemySpawn(gametimer);
                PrintSpace();
                PrintBoard();
                Thread.Sleep(10);
                gametimer += 1;
                

            } while (teszt != 1);
        }
    }
}
