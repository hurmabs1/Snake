namespace Snake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameBoard.PrintBoard();
            var snake = new Snake();
            var fruit = new Fruit();
            snake.InitializeSnake();

            while (snake.IsAlive)
            {
                fruit.SpawnFruit(snake);
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.W:
                            if (snake.CurrentDirection != Direction.Down)
                            {
                                snake.CurrentDirection = Direction.Up;

                            }
                            break;
                        case ConsoleKey.S:
                            if (snake.CurrentDirection != Direction.Up)
                            {
                                snake.CurrentDirection = Direction.Down;

                            }
                            break;
                        case ConsoleKey.A:
                            if (snake.CurrentDirection != Direction.Right)
                            {
                                snake.CurrentDirection = Direction.Left;

                            }
                            break;
                        case ConsoleKey.D:
                            if (snake.CurrentDirection != Direction.Left)
                            {
                                snake.CurrentDirection = Direction.Right;

                            }
                            break;


                    }

                   
                }

                 snake.Move(false);
                    if (snake.IsAlive == false) break;

                    snake.UpdateSnakeVisuals(false);
                    Thread.Sleep(100);



               

            }
        }
    }
}
