using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public class Fruit
    {
        public char skin { get; set; }

        public int X { get; set; }

        public int Y { get; set; }



        public Fruit()
        {
            skin = '@';
            X = Random.Shared.Next(1, 74);
            Y = Random.Shared.Next(1, 29);

        }

        public void SpawnFruit(Snake snake)
        {
            while (true)


            {

                X = Random.Shared.Next(1, 74);
                Y = Random.Shared.Next(1, 29);

                if (!snake.Body.Contains((X,Y)))
                {
                    GameBoard.DrawAt(X, Y, skin);
                    break;
                }
            }

        }
        public bool IsAte(Snake snake)
        {
            if (snake.Body.Contains((X, Y)))
            {   
                GameBoard.ClearAt(X, Y);
                return true;
            }
            return false;
        }
    }

   
    
}
