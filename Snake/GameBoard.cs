
using System.Collections.Generic;
using System.Text;

using System;

public static class GameBoard
{
    public static int Width { get; }

    public static int Height { get; }

    public static int Counter {  get; }

   


     static GameBoard()
    {
        Counter = 0;
        Width = 75;
        Height = 30;

        if (OperatingSystem.IsWindows())
        {
            Console.WindowHeight = Height;
            Console.WindowWidth = Width;
        }
    }

    public static void PrintBoard()
    {   
        Console.Clear();
        Console.CursorVisible = false;
        Console.Write(new string('█', Width));
        for (int i = 1; i < Height - 1; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write('█');
            Console.SetCursorPosition(Width - 1, i);
            Console.Write('█');

        }
        Console.SetCursorPosition(0, Height - 1);
        Console.Write(new string('█', Width));
    }

    public static void DrawAt(int x, int y, char symbol)
    {
        if ((x > 0 && x < Width -1) && (y > 0 && y < Height -1))
        {
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
        }
        else return;
    }

    public static void ClearAt(int x, int y)
    {
        if ((x > 0 && x < Width - 1) && (y > 0 && y < Height - 1))
        {
            Console.SetCursorPosition(x, y);
            Console.Write(" ");
        }
        else return;
    }
}

