using System;
using System.Collections.Generic;

class Ship
{
    public string Type;
    public int Length;
    public int StartX;
    public int StartY;
    public bool IsHorizontal;
    public int Hits;

    public Ship(string type, int length, int startX, int startY, bool isHorizontal)
    {
        Type = type;
        Length = length;
        StartX = startX;
        StartY = startY;
        IsHorizontal = isHorizontal;
        Hits = 0;
    }

    public bool Hit()
    {
        Hits++;
        return Hits == Length;
    }

    public string GetShipType()
    {
        return Type;
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"{Type}: {Hits} из {Length} палуб повреждено");
    }

    //игровое поле
    class GameField
    {
        public int Size = 10; //поле 10х10
        public Ship[,] grid; //массив для кораблеЙ 
        public List<Ship> ships; //список кораблей
        public bool[,] hitMarks; //массив выстрелов

        public GameField()
        {
            //таблица
            grid = new Ship[Size, Size];
            ships = new List<Ship>(); //список кораблей 
            hitMarks = new bool[Size, Size];//таблица отметок
        }

        public bool AddShip(Ship ship)
        { //координаты начала
            int startX = ship.StartX;
            int startY = ship.StartY;
            int length = ship.Length;
            bool isHorizontal = ship.IsHorizontal;

            //проверяю границы
            if (isHorizontal)//горизонт
            {
                if (startY + length > Size)
                {
                    Console.WriteLine(" Корабль " + ship.GetShipType() + " выходит за границу!");
                    return false;
                }
            }
            else //вертикаль
            {
                if (startX + length > Size)
                {
                    Console.WriteLine(" Корабль " + ship.GetShipType() + " выходит за границу!");
                    return false;
                }
            }

            // проверяю клетки
            for (int i = 0; i < length; i++)
            {
                int x = startX;
                int y = startY;
                //если свобрдный то 
                if (isHorizontal)
                {
                    y = startY + i;
                }
                else
                {
                    x = startX + i;
                }
                //клетка занята
                if (grid[x, y] != null)
                {
                    Console.WriteLine("Ошибка: Клетка (" + (x + 1) + "," + (y + 1) + ") уже занята!");
                    return false;
                }
            }

            // размещение корабля
            for (int i = 0; i < length; i++)
            {
                int x = startX;
                int y = startY;

                if (isHorizontal)
                {
                    y = startY + i;
                }
                else
                {
                    x = startX + i;
                }
                //ссылка на корабль
                grid[x, y] = ship;
            }

            ships.Add(ship);
            Console.WriteLine("Корабль " + ship.GetShipType() + " добавлен!");
            return true;
        }
        //обработка выстрела
        public bool ReceiveShot(int x, int y)
        {
            int arrayX = x - 1;//для индекса массива
            int arrayY = y - 1;//ттут тоже

            if (arrayX < 0 || arrayX >= Size || arrayY < 0 || arrayY >= Size) //координаты  в пределе от 1 до 10
            {
                Console.WriteLine("Ошибка");
                return false;
            }

            hitMarks[arrayX, arrayY] = true; //стрельнули
            Ship ship = grid[arrayX, arrayY]; //получение корабля


            //промах
            if (ship == null)
            {
                Console.WriteLine("Промах (" + x + "," + y + ")");
                return false;
            }
            //попал
            Console.WriteLine("Попадание в " + ship.GetShipType() + " (" + x + "," + y + ")");
            bool isDestroyed = ship.Hit();//увеличить попадания

            if (isDestroyed)//если уничтожили
            {
                Console.WriteLine("Корабль " + ship.GetShipType() + " уничтожен");
            }

            return true;
        }
        //все ли уничтожено
        public bool AllShipsDestroyed()
        {
            foreach (Ship ship in ships)
            {
                if (ship.Hits < ship.Length)
                {//что-то етсь
                    return false;
                }
            }
            return true;//конец
        }
        //вывод игрового поля
        public void PrintField(bool hideShips)
        {
            Console.Clear();
            Console.WriteLine("морской бой");

            //номера столбцов

            Console.Write("   ");
            for (int col = 1; col <= Size; col++)
            {
                Console.Write(" " + col + " ");
            }
            Console.WriteLine();
            //строки поля
            for (int row = 0; row < Size; row++)
            {
                int rowNumber = row + 1;

                if (rowNumber < 10)
                {
                    Console.Write(" " + rowNumber + " ");
                }
                else
                {
                    Console.Write(" " + rowNumber);
                }

                //клетки в строке
                for (int col = 0; col < Size; col++)
                {//корабль где он
                    Ship ship = grid[row, col];
                    //вода дефолтом
                    char symbol = '~';
                    //если уже  стреляли в корабль
                    if (hitMarks[row, col])
                    {
                        if (ship != null && ship.Hits < ship.Length)//подбили
                        {
                            symbol = '#';
                        }
                        else if (ship != null && ship.Hits == ship.Length)//уничтожили
                        {
                            symbol = 'X';
                        }
                        else//промах
                        {
                            symbol = 'o';
                        }
                    }
                    else//ваще не стреляли
                    {
                        if (ship != null && !hideShips)
                        {
                            symbol = 'S';
                        }
                        else
                        {
                            symbol = '~';
                        }
                    }

                    Console.Write(" " + symbol + " ");
                }
                Console.WriteLine();
            }


        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField();//поле

            Console.WriteLine("Расстановка кораблей");

            Ship battleship = new Ship("Линкор", 4, 0, 0, true);
            field.AddShip(battleship);

            Ship cruiser = new Ship("Крейсер", 3, 0, 6, false);
            field.AddShip(cruiser);

            Ship destroyer1 = new Ship("Эсминец", 2, 7, 0, true);
            field.AddShip(destroyer1);

            Ship destroyer2 = new Ship("Эсминец", 2, 7, 5, false);
            field.AddShip(destroyer2);

            Ship boat = new Ship("Катер", 1, 9, 9, true);
            field.AddShip(boat);//добавить катер на поле

            Console.WriteLine("Нажмите любую клавишу для начала игры...");
            Console.ReadKey();//ожилание нажатия

            int totalShots = 0;// счетчик выстрелов

            //игра пока все не убили
            while (!field.AllShipsDestroyed())
            {
                field.PrintField(true);//показ поля кроме кораблей

                Console.Write("Введите координаты (X Y) или q для выхода: ");
                string input = Console.ReadLine();
                // если выйти из игры
                if (input == "q" || input == "Q")
                {
                    Console.WriteLine("Игра прервана!");
                    return;
                }

                string[] parts = input.Split(' ');//разбиваю строку на массив
                bool isValid = true;  // флаг правильности ввода

                if (parts.Length != 2)
                {
                    Console.WriteLine(" Введите два числа через пробел (например: 6 7)");
                    isValid = false;
                }

                int x = 0;
                int y = 0;

                // числа ли это
                if (isValid)
                {
                    if (!int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y))
                    {
                        Console.WriteLine(" Введите числа!");
                        isValid = false;
                    }
                }

                //  координаты от 1 до 10
                if (isValid)
                {
                    if (x < 1 || x > 10 || y < 1 || y > 10)
                    {
                        Console.WriteLine("Ошибка! Координаты должны быть от 1 до 10!");
                        isValid = false;
                    }
                }

                // если все правильно 
                if (isValid)
                {
                    totalShots++;
                    bool hit = field.ReceiveShot(x, y);
                    Console.WriteLine("Выстрел #" + totalShots + ": " + (hit ? "ПОПАДАНИЕ!" : "ПРОМАХ!"));
                }

                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }

            // Победа!
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║         ПОБЕДА!                  ║");
            Console.WriteLine("║    Вы уничтожили все корабли!    ║");
            Console.WriteLine("║    Выстрелов: " + totalShots + "                 ║");
            Console.WriteLine("╚══════════════════════════════════╝");

            Console.WriteLine("\nФинальное поле:");
            field.PrintField(false);
            Console.ReadKey();
        }
    }
}