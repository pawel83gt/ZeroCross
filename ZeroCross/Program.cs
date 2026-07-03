string[,] map = new string[3, 3]
{
    {"1 ", "2 ", "O " },
    {"4 ", "5 ", "6 " },
    {"X ", "8 ", "9 " },
};

PrintMap(map);


static void PrintMap(string[,] map)
{
    Console.Write(map[0,0]);
    Console.Write(map[0, 1]);
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine(map[0, 2]);
    Console.ResetColor();
    Console.Write(map[1, 0]);
    Console.Write(map[1, 1]);
    Console.WriteLine(map[1, 2]);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write(map[2, 0]);
    Console.ResetColor();
    Console.Write(map[2, 1]);
    Console.WriteLine(map[2, 2]);
}


