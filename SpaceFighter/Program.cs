
using System.Data.Common;
using System.Diagnostics;
using System.Threading;

namespace SpaceFighter
{
    internal class Program
    {
        static Stopwatch sw = new Stopwatch();
        static int row = Console.WindowHeight - 2;
        static int column =Console.WindowWidth - 1;
        static char[,] space = new char[row, column];
        static char[,] prevSpace = new char[row, column];
        static char[] ship = new char[column];
        static char[] prevShip = new char[column];
        static Random r = new Random();
        static int destroyed = 0;
        static int prevDestroyed = -1;
        static int timerAmount = 150;
        static int prob = 4;

        static int GameOver(int lost)
        {
            lost = 1;
            return lost;
        }
        
        static void ScoreBoard(int destroyed)
        {
            if (destroyed != prevDestroyed)
            {
                Console.SetCursorPosition(0,0);
                Console.WriteLine($"Score: {destroyed}     ");
                prevDestroyed = destroyed;
            }
        }
        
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
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Score: {destroyed}     ");
            prevDestroyed = destroyed;

        }
        static int EnemySpawn(int timer)
        {
            if (timer == timerAmount) {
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
        static (int,int) EnemyMovement(int timer, int lost)
        {
            if (timer == timerAmount)
            {
                int last = space.GetLength(0) - 1;
                for (int j = 0; j < space.GetLength(1); j++)
                    if (space[last, j] == 'V')
                    {
                        space[last, j] = ' ';
                        lost = GameOver(lost);
                    }
            }

            for (int i = space.GetLength(0) - 1; i > 0; i--)
            {
                for (int j = space.GetLength(1) - 1; j >= 0; j--)
                {
                    if (space[i - 1, j] == 'V' && timer == timerAmount)
                    {
                        space[i, j] = space[i - 1, j];
                        space[i - 1, j] = ' ';
                    }
                }
            }
            return (timer, lost);
        }
        static void Shooting(int status)
        {
            space[row-1, status] = 'I';
        }
        static int Bullet()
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
                            destroyed ++;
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
            return destroyed;
            
        }
        static void Credits()
        {
            sw.Stop();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Vesztettél!\n Lelőttél {destroyed}db hajót \n {Math.Round(sw.Elapsed.TotalSeconds, 2)} másodperc volt a játékidőd");
            Thread.Sleep(4000);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Készítette:\n Bakos Krisztián \n Gebhard Kornél \n Horváth László");
        }
        static (int,int) Placent(int timer, int lost)
        {
            timer = EnemySpawn(timer);
            (timer,lost) = EnemyMovement(timer, lost);
            Bullet();
            if (timer == timerAmount) timer = 0; 
            return (timer,lost);
        }
        
        static void Main(string[] args)
        {
            sw.Start();
            int gametimer = 0;
            Console.CursorVisible = false;
            int status = column / 2;
            int lost = 0;
            destroyed = 0;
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
                (gametimer,lost) = Placent(gametimer, lost);
                ScoreBoard(destroyed);
                PrintSpace();
                PrintBoard();
                Thread.Sleep(10);
                gametimer += 1;
                

            } while (lost != 1);
            Credits();
        }
    }
}