using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public class Snake
    {
        public List<(int X, int Y)> Body { get; set; }
        public Direction CurrentDirection { get; set; }

        public bool IsAlive { get; set; }

        public Snake()
        {
            Body = new List<(int X, int Y)>(3) { (GameBoard.Width / 2, GameBoard.Height / 2), (GameBoard.Width / 2 - 1, GameBoard.Height / 2), (GameBoard.Width / 2 - 2, GameBoard.Height / 2) };
            CurrentDirection = Direction.right;
            IsAlive = true;
        }
        public void Show()
        {
            for (int i = 0; i < Body.Count; i++)
            {
                GameBoard.DrawAt(Body[i].X, Body[i].Y, '█');
            }
        }
    }
}
