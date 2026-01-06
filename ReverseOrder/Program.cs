namespace ReverseOrder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize variables
            string text;

            Console.Write("Enter a string: ");
            text = Console.ReadLine();

            Console.WriteLine("Characters of the string in reverse order:");

            for (int i = text.Length - 1; i >= 0; i--)//loop through each character in the string in reverse order
            {
                Console.WriteLine(text[i]);//print each character
            }

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
