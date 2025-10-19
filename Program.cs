namespace Labb7AI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, can you guess the random word? You have 3 attempts!");

            Game game = new Game();
            game.Start();

            Console.ReadKey();
           
        }
    }
}

