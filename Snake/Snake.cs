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
        public void ShowSnake()
        {
            for (int i = 0; i < Body.Count; i++)
            {
                if (Body[i].X == GameBoard.Width / 2 && Body[i].Y == GameBoard.Height / 2)
                {
                    GameBoard.DrawAt(Body[i].X, Body[i].Y, '*');
                }
                else GameBoard.DrawAt(Body[i].X, Body[i].Y, '0');
            }
        }

        public void Move()
        {
            var newHead = Body[0];
            switch (CurrentDirection)
            {
                case Direction.left:
                    
                        newHead = (X: Body[0].X - 1, Y: Body[0].Y);
                        break;
                    


                case Direction.right:
                    
                        newHead = (X: Body[0].X + 1, Y: Body[0].Y);
                        break;
                    

                case Direction.up:
                    
                        newHead = (X: Body[0].X, Y: Body[0].Y - 1);
                        break;
                    

                case Direction.down:
                    
                        newHead = (X: Body[0].X, Y: Body[0].Y + 1);
                        break;
                    
            }

            for (int i = 0; i < Body.Count; ++i)
            {
                if ((Body[i].X < 1 || Body[i].X > GameBoard.Width - 1) || (Body[i].Y < 1 || Body[i].Y > GameBoard.Height - 1))
                {
                    IsAlive = false;
                    return;
                }
            }

            for (int i = 0; i < Body.Count; ++i)
            {
                if (Body[i].X == newHead.X && Body[i].Y == newHead.Y)
                {
                    IsAlive = false;
                    return;
                }
            }

            Body.Insert(0, newHead);
        }
    }
}
