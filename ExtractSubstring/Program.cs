namespace ExtractSubstring
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize variables
            string text, result = "";//result will hold the extracted substring
            int start, length;

            Console.Write("Enter a string: ");
            text = Console.ReadLine();

            Console.Write("Enter starting position: ");
            start = int.Parse(Console.ReadLine());

            Console.Write("Enter length of substring: ");
            length = int.Parse(Console.ReadLine());

            // Extract substring manually
            for (int i = start; i < start + length && i < text.Length; i++)//
            {//loop from starting position to starting position + length
                result += text[i];//append each character to result
            }

            Console.WriteLine("Extracted substring: " + result);

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
