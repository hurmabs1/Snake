namespace Snake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameBoard.PrintBoard();
            var snake = new Snake();
            var fruit = new Fruit();
            fruit.SpawnFruit(snake);
            snake.InitializeSnake();

            while (snake.IsAlive)
            {
                if (fruit.IsAte(snake))
                {
                    fruit.SpawnFruit(snake);
                    GameBoard.Counter += 10;
                }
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

                        case ConsoleKey.UpArrow:
                            if (snake.CurrentDirection != Direction.Down)
                            {
                                snake.CurrentDirection = Direction.Up;

                            }
                            break;
                        case ConsoleKey.DownArrow:
                            if (snake.CurrentDirection != Direction.Up)
                            {
                                snake.CurrentDirection = Direction.Down;

                            }
                            break;
                        case ConsoleKey.LeftArrow:
                            if (snake.CurrentDirection != Direction.Right)
                            {
                                snake.CurrentDirection = Direction.Left;

                            }
                            break;
                        case ConsoleKey.RightArrow:
                            if (snake.CurrentDirection != Direction.Left)
                            {
                                snake.CurrentDirection = Direction.Right;

                            }
                            break;


                    }

                   
                }

                 snake.Move(fruit.IsAte(snake));
                    if (snake.IsAlive == false) break;

                    snake.UpdateSnakeVisuals(fruit.IsAte(snake));
                    Thread.Sleep(100);



               

            }
            Console.SetCursorPosition(GameBoard.Width/2,GameBoard.Height/2);
            Console.WriteLine($"Counter: {GameBoard.Counter}");

            Console.ReadKey(true);
        }
    }
}
