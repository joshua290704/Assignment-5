namespace TotalCharacters
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //initialize variables
            string text;
            int alphabets = 0, digits = 0, specialChars = 0;

            Console.Write("Enter a string: ");
            text = Console.ReadLine();

            for (int i = 0; i < text.Length; i++)//loop through each character in the string
            {
                char ch = text[i];//get the current character

                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z'))//check if the character is an alphabet
                {
                    alphabets++;//increment alphabet count
                }
                else if (ch >= '0' && ch <= '9')//check if the character is a digit
                {
                    digits++;//increment digit count
                }
                else//if the character is neither an alphabet nor a digit, it is a special character
                {
                    specialChars++;//increment special character count
                }
            }

            Console.WriteLine("Alphabets: " + alphabets);
            Console.WriteLine("Digits: " + digits);
            Console.WriteLine("Special characters: " + specialChars);

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
