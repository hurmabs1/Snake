namespace Snake
{
    internal class Program
    {
        static void Main(string[] args)
        {
          GameBoard.PrintBoard();
            var snake = new Snake();
            snake.ShowSnake();
        

            Console.ReadKey();

        }
    }
}
