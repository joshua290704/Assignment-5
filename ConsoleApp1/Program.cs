namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize variables
            string text;
            int count = 0;

            Console.Write("Enter a string: ");
            text = Console.ReadLine();

            foreach (char c in text)//loop through each character in the string
            {
                count++;//increment count for each character
            }

            Console.WriteLine("Length of the string is: " + count);


            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine(); 
        }
    }
}
