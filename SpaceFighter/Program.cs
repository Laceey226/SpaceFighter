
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
                        Console.SetCursorPosition(i, row);
                        Console.Write(ship[i]);
                        prevShip[i] = ship[i];
                    }
            }
            
        }
        static int EnemySpawn(int timer)
        {
            if (timer == 150) {
                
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
            }
                return timer;
        }
        static int EnemyMovement(int timer)
        {
            for (int i = space.GetLength(0) - 1; i > 0; i--)
            {
                for (int j = space.GetLength(1) - 1; j > 0; j--)
                {
                    if (space[i - 1, j] == 'V' && timer == 150)
                    {
                        space[i, j] = space[i - 1, j];
                        space[i - 1, j] = ' ';
                    }
                }
            }
            return timer;
        }
        static void Shooting(int status)
        {
            space[row-1, status] = 'I';
        }
        static void Bullet()
        {
            for (int i = 0; i < space.GetLength(0); i++)
            {
                for (int j = 0; j < space.GetLength(1); j++)
                {
                    if (space[i, j] == 'I' && i > 0)
                    {
                        if (space[i - 1, j] == 'V')
                        {
                            space[i, j] = ' ';
                            space[i - 1, j] = ' ';
                            // destroyed ++;
                        }
                        else
                        {
                            space[i - 1, j] = space[i, j];
                            space[i, j] = ' ';
                        }

                    }
                    if (space[i, j] == 'I' && i == 0)
                    {
                        space[i, j] = ' ';
                    }

                }
            }
        }
        static int Placent(int timer)
        {
            timer = EnemySpawn(timer);
            timer = EnemyMovement(timer);
            Bullet();
            if (timer == 150) timer = 0; 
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
                    if (keys == ConsoleKey.UpArrow)
                    {
                        Shooting(status);
                    }
                }
                gametimer = Placent(gametimer);
                PrintSpace();
                PrintBoard();
                Thread.Sleep(10);
                gametimer += 1;
                

            } while (teszt != 1);
        }
    }
}
