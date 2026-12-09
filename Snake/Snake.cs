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
            CurrentDirection = Direction.Right;
            IsAlive = true;
        }
        public void InitializeSnake()
        {
            for (int i = 0; i < Body.Count; i++)
            {
                if (Body[i].X == GameBoard.Width / 2 && Body[i].Y == GameBoard.Height / 2)
                {
                    GameBoard.DrawAt(Body[i].X, Body[i].Y, '█');
                }
                else GameBoard.DrawAt(Body[i].X, Body[i].Y, '*');
            }
        }

        public void Move(bool ateFood)
        {
            var newHead = Body[0];
            switch (CurrentDirection)
            {
                case Direction.Left:
                    
                        newHead = (X: Body[0].X - 1, Y: Body[0].Y);
                        break;
                    


                case Direction.Right:
                    
                        newHead = (X: Body[0].X + 1, Y: Body[0].Y);
                        break;
                    

                case Direction.Up:
                    
                        newHead = (X: Body[0].X, Y: Body[0].Y - 1);
                        break;
                    

                case Direction.Down:
                    
                        newHead = (X: Body[0].X, Y: Body[0].Y + 1);
                        break;
                    
            }

           
                if ((newHead.X < 1 || newHead.X > GameBoard.Width - 2) || (newHead.Y < 1 || newHead.Y > GameBoard.Height - 2))
                {
                    IsAlive = false;
                    return;
                }
            

            for (int i = 0; i < Body.Count; ++i)
            {
                if (i == Body.Count - 1 && ateFood == false) continue;
                
                if (Body[i].X == newHead.X && Body[i].Y == newHead.Y)
                {
                    IsAlive = false;
                    return;
                }
            }

            Body.Insert(0, newHead);
           
        }

        public void UpdateSnakeVisuals(bool ateFood)
        {
            GameBoard.DrawAt(Body[0].X, Body[0].Y, '█');
            GameBoard.DrawAt(Body[1].X, Body[1].Y, '*');
            if (!ateFood)
            {
                GameBoard.ClearAt(Body[Body.Count - 1].X, Body[Body.Count - 1].Y);
                Body.RemoveAt(Body.Count - 1);
            }
        }
    }
}
