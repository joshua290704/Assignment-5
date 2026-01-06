namespace CompareStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize variables
            string str1, str2;
            bool isEqual = true;
            int i = 0;

            Console.Write("Enter first string: ");
            str1 = Console.ReadLine();

            Console.Write("Enter second string: ");
            str2 = Console.ReadLine();

            // Compare lengths manually
            int len1 = 0, len2 = 0;
            // Calculate length of str1
            foreach (char c in str1)
                len1++;
            // Calculate length of str2
            foreach (char c in str2)
                len2++;

            if (len1 != len2)// If lengths differ, strings are not equal
            {
                isEqual = false;//strings are not equal
            }
            else
            {// If lengths are equal, compare character by character
                // Compare characters one by one
                while (i < len1)
                {
                    if (str1[i] != str2[i])// If any character differs
                    {
                        isEqual = false;//strings are not equal
                        break;
                    }
                    i++;// Move to the next character
                }
            }

            if (isEqual)// If all characters matched
                Console.WriteLine("Both strings are equal.");
            else// If any character differed
                Console.WriteLine("Strings are not equal.");


            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
