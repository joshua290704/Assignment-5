namespace WordsCount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize variables
            string text;
            int count = 0;
            bool inWord = false;

            Console.Write("Enter a string: ");
            text = Console.ReadLine();

            for (int i = 0; i < text.Length; i++)//loop through each character in the string
            {//check if the character is not a space
                if (text[i] != ' ')
                {
                    if (!inWord)//if we are not already in a word
                    {
                        count++;//increment word count
                        inWord = true;//    set inWord to true
                    }
                }
                else
                {
                    inWord = false;//set inWord to false
                }
            }

            Console.WriteLine("Total number of words: " + count);


            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
