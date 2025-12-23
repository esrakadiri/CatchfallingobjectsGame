using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static int width;
    static int height;

    static int playerPos;
    static int score;
    static int lives;

    static Random rand = new Random();

    static List<int> fallingX = new List<int>();
    static List<int> fallingY = new List<int>();
    static List<int> fallingValue = new List<int>();
    static List<string> fallingType = new List<string>();

    static void Main()
    {
        Console.CursorVisible = false;

        // FULLSCREEN
        width = Console.WindowWidth;
        height = Console.WindowHeight - 5;
        Console.SetBufferSize(width, height + 5);

        StartScreen();
        StartGame();
    }

    // -------------------------
    // START SCREEN me ASCII CENTERED
    // -------------------------
    static void StartScreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;

        string[] art = new string[]
        {
            "██████  ███████ ███    ███ ███████",
            "██      ██   ██ ████  ████ ██      ",
            "██████  ███████ ██ ████ ██ █████   ",
            "██   █  ██   ██ ██  ██  ██ ██      ",
            "██████  ██   ██ ██      ██ ███████"
        };

        int startRow = (height - art.Length) / 2;
        foreach (string line in art)
        {
            int startCol = (width - line.Length) / 2;
            Console.SetCursorPosition(startCol, startRow++);
            Console.WriteLine(line);
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        string prompt = "PRESS ENTER TO START";
        Console.SetCursorPosition((width - prompt.Length) / 2, startRow + 2);
        Console.WriteLine(prompt);

        Console.ResetColor();

        while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
    }

    // -------------------------
    // GAME ENGINE
    // -------------------------
    static void StartGame()
    {
        playerPos = width / 2;
        score = 0;
        lives = 3; // 3 lives

        fallingX.Clear();
        fallingY.Clear();
        fallingValue.Clear();
        fallingType.Clear();

        while (lives > 0)
        {
            Console.SetCursorPosition(0, 0);

            // Spawn object vetëm 33% të herëve
            if (rand.Next(0, 3) == 0)
                SpawnObject();

            DrawGame();
            HandleInput();
            MoveObjects();
            CheckCollisions();
            DrawHUD();

            Thread.Sleep(80);
        }

        GameOverScreen();
    }

    static void SpawnObject()
    {
        int chance = rand.Next(100);

        fallingX.Add(rand.Next(0, width));
        fallingY.Add(0);

        if (chance < 60)
        {
            fallingValue.Add(rand.Next(1, 4));
            fallingType.Add("normal");
        }
        else if (chance < 85)
        {
            fallingValue.Add(5);
            fallingType.Add("bonus");
        }
        else
        {
            fallingValue.Add(0);
            fallingType.Add("danger");
        }
    }

    static void DrawGame()
    {
        char[,] screen = new char[height, width];

        // Mbush me bosh
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                screen[y, x] = ' ';

        // Vendos objektet
        for (int i = 0; i < fallingX.Count; i++)
        {
            if (fallingY[i] < height)
            {
                char symbol = fallingType[i] switch
                {
                    "normal" => 'O',
                    "bonus" => '*',
                    "danger" => 'X',
                    _ => '?'
                };

                screen[fallingY[i], fallingX[i]] = symbol;
            }
        }

        // Vendos lojtarin (● simbolizon lojtari)
        if (playerPos < width && playerPos >= 0)
            screen[height - 1, playerPos] = '●';


        // Vizato ekranin
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char c = screen[y, x];

                if (c == 'O') Console.ForegroundColor = ConsoleColor.Yellow;
                else if (c == '*') Console.ForegroundColor = ConsoleColor.Cyan;
                else if (c == 'X') Console.ForegroundColor = ConsoleColor.Red;
                else if (c == '●') Console.ForegroundColor = ConsoleColor.Green;
                else Console.ForegroundColor = ConsoleColor.White;

                Console.Write(c);
            }
            Console.WriteLine();
        }

        Console.ResetColor();
    }

    static void HandleInput()
    {
        while (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.LeftArrow && playerPos > 0)
                playerPos--;

            if (key == ConsoleKey.RightArrow && playerPos < width - 1)
                playerPos++;
        }
    }

    static void MoveObjects()
    {
        for (int i = 0; i < fallingY.Count; i++)
            fallingY[i]++;
    }

    static void CheckCollisions()
    {
        for (int i = fallingX.Count - 1; i >= 0; i--)
        {
            if (fallingY[i] >= height - 1)
            {
                bool caught = fallingX[i] == playerPos;

                if (caught)
                {
                    if (fallingType[i] == "danger")
                        lives--;
                    else
                        score += fallingValue[i];
                }

                fallingX.RemoveAt(i);
                fallingY.RemoveAt(i);
                fallingValue.RemoveAt(i);
                fallingType.RemoveAt(i);
            }
        }
    }

    static void DrawHUD()
    {
        Console.SetCursorPosition(0, height);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Score: {score}   Lives: {lives}       ");
        Console.ResetColor();
    }

    static void GameOverScreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;

        Console.SetCursorPosition(width / 2 - 4, height / 2);
        Console.Write("GAME OVER");

        Console.ResetColor();
        Console.SetCursorPosition(width / 2 - 6, height / 2 + 2);
        Console.Write($"Score: {score}");

        Console.SetCursorPosition(width / 2 - 12, height / 2 + 4);
        Console.Write("Press ENTER to Play Again");

        while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }

        StartGame();
    }
}
