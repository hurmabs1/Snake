namespace Snake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameBoard.PrintBoard();
            GameBoard.DrawAt(10, 10, '5');
            GameBoard.DrawAt(100, 10, '7');
            GameBoard.ClearAt(10, 10);

            Console.ReadKey();

        }
    }
}
