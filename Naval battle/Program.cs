using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naval_battle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField();
            int totalShots = 0;
            Console.WriteLine("РАССТАНОВКА КОРАБЛЕЙ");
            // Линкор (4 палубы) 
            Ship ship1 = new Ship("Линкор", 4, 0, 0, true);
            field.AddShip(ship1);
            Console.WriteLine("Линкор добавлен");
            // Крейсер (3 палубы)
            Ship ship2 = new Ship("Крейсер", 3, 2, 2, false);
            field.AddShip(ship2);
            Console.WriteLine("Крейсер добавлен");
            // Эсминец 1 (2 палубы) 
            Ship ship3 = new Ship("Эсминец", 2, 5, 7, true);
            field.AddShip(ship3);
            Console.WriteLine("Эсминец 1 добавлен");
            // Эсминец 2 (2 палубы) 
            Ship ship4 = new Ship("Эсминец", 2, 7, 1, false);
            field.AddShip(ship4);
            Console.WriteLine("Эсминец 2 добавлен");
            // Катер (1 палуба)
            Ship ship5 = new Ship("Катер", 1, 9, 9, true);
            field.AddShip(ship5);
            Console.WriteLine("Катер добавлен");
            Console.WriteLine("\nНажмите любую клавишу для начала игры...");
            Console.ReadKey();
            while (!field.AllShipsDestroyed())
            {
                Console.Clear();
                Console.WriteLine("МОРСКОЙ БОЙ ");
                field.PrintField(true);
                Console.WriteLine($"Выстрелов сделано: {totalShots}");
                Console.WriteLine();
                int x, y;
                Console.Write("Введите X (1-10): ");
                while (!int.TryParse(Console.ReadLine(), out x) || x < 1 || x > 10)
                {
                    Console.Write("Ошибка! Введите число от 1 до 10: ");
                }

                Console.Write("Введите Y (1-10): ");
                while (!int.TryParse(Console.ReadLine(), out y) || y < 1 || y > 10)
                {
                    Console.Write("Ошибка! Введите число от 1 до 10: ");
                }
                totalShots++;
                field.ReceiveShot(x, y);
                if (field.AllShipsDestroyed())
                {
                    break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        class Ship
        {
            public string Type;
            public int Length;
            public int StartX;
            public int StartY;
            public bool IsHorizontal;
            public int Hits;

            public Ship(string type, int leneght, int startX, int startY, bool isHorizontal)
            {
                Type = type;
                Length = leneght;
                StartX = startX;
                StartY = startY;
                IsHorizontal = isHorizontal;
                Hits = 0;
            }
            public bool Hit()
            {
                Hits++;
                if (Hits == Length)
                {
                    return true;
                }
                return false;
            }
            public string GetShipType()
            {
                return Type;
            }
            public void DisplayStatus()
            {
                Console.WriteLine(Type + " :" + Hits + "из" + Length + " палуб повреждено");
            }
            public bool Destroyed()
            {
                return Hits == Length;
            }
        }
        class GameField
        {
            public int Size = 10;
            public Ship[,] grid;
            public List<Ship> ships;
            public bool[,] ShotMark;
            public GameField()
            {
                grid = new Ship[Size, Size];
                ships = new List<Ship>();
                ShotMark = new bool[Size, Size];
            }
            public bool AddShip(Ship ship)
            {
                if (ship.StartX < 0 || ship.StartX >= Size || ship.StartY < 0 || ship.StartY >= Size)
                    return false;
                if (ship.IsHorizontal)
                {
                    if (ship.StartY + ship.Length > Size)
                        return false;
                }
                else
                {
                    if (ship.StartX + ship.Length > Size)
                        return false;
                }
                for (int i = 0; i < ship.Length; i++)
                {
                    int x = ship.StartX + (ship.IsHorizontal ? 0 : i);
                    int y = ship.StartY + (ship.IsHorizontal ? i : 0);

                    if (grid[x, y] != null)
                        return false;
                }
                for (int i = 0; i < ship.Length; i++)
                {
                    int x = ship.StartX + (ship.IsHorizontal ? 0 : i);
                    int y = ship.StartY + (ship.IsHorizontal ? i : 0);
                    grid[x, y] = ship;
                }
                ships.Add(ship);
                return true;
            }
            public bool ReceiveShot(int x, int y)
            {
                if (x < 0 || x >= Size || y < 0 || y >= Size)
                {
                    Console.WriteLine("Ошибка, координаты не в пределах поля");
                    return false;
                }
                ShotMark[x, y] = true;
                if (grid[x, y] == null)
                {
                    Console.WriteLine("Промах");
                    return false;
                }
                Ship ship = grid[x, y];
                bool isDestroyed = ship.Hit();
                Console.WriteLine($"Попадение в {ship.GetShipType()}");
                if (isDestroyed)
                {
                    Console.WriteLine($"{ship.GetShipType()} уничтожен");
                }
                return true;
            }
            public bool AllShipsDestroyed()
            {
                foreach (Ship ship in ships)
                {
                    if (!ship.Destroyed())
                        return false;
                }
                return true;
            }
            public void PrintField(bool hideShips)
            {
                Console.Write($"   ");
                for (int i = 1; i <= Size; i++)
                {
                    Console.Write($"{i,3} ");
                }
                Console.WriteLine();
                Console.Write($"    ");
                for (int i = 1; i <= Size; i++)
                {
                    Console.Write($"____");
                }
                Console.WriteLine();
                for (int j = 1; j <= Size; j++)
                {
                    Console.Write($"{j,2} |");
                    for (int i = 1; i <= Size; i++)
                    {
                        Ship ship = grid[i - 1, j - 1];
                        bool shot = ShotMark[i - 1, j - 1];
                        char s = ' ';
                        if (shot)
                        {
                            if (ship == null)
                            {
                                s = 'o';
                            }
                            else if (ship.Destroyed())
                            {
                                s = 'X';
                            }
                            else
                            {
                                s = '#';
                            }
                        }
                        else
                        {
                            if (!hideShips && ship != null)
                            {
                                s = 'S';
                            }
                            else
                            {
                                s = '~';
                            }
                        }
                        Console.Write($" {s}  ");
                    }
                    Console.WriteLine($"|");
                }
                Console.Write($"    ");
                for (int i = 1; i <= Size; i++)
                {
                    Console.Write($"----");
                }
                Console.WriteLine();
            }
        }
    }
}
