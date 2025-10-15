namespace StringHandling12B25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string myString = "This is a string which contains some characters";
            // length
            Console.WriteLine(myString.Length);
            
            Console.WriteLine(myString.ToUpper());
            Console.WriteLine(myString.ToLower());

            //position

            Console.WriteLine(myString[5]); // prints 'i'
            Console.WriteLine(myString.IndexOf("is")); // prints 2
            Console.WriteLine(myString.IndexOf("BOB")); // prints -1 (not found)
            Console.WriteLine(myString.Contains("z")); // prints False

            // substring
            Console.WriteLine(myString.Substring(3));// from index 3 to end
            Console.WriteLine(myString.Substring(3, 4)); // from index 3, take 4 characters

            // concatenation
            string firstName = "Mr";
            string lastName = "Stone";
            Console.WriteLine(firstName + " "+ lastName);
            Console.WriteLine($"Your name is: {firstName} {lastName}");
            int age = 45;
            Console.WriteLine($"Your name is: {firstName} {lastName} and you are {age/2} years old");

            //character codes
            char myChar = 'A';
            Console.WriteLine(Convert.ToInt32(myChar));
            Console.WriteLine(Convert.ToChar(97));
            Console.WriteLine('a' >90);
            Console.WriteLine(Convert.ToInt32('5')<6);
            Console.WriteLine(('5'-'0')<6);

            string numString = "12345";
            int sum = 0;
            for (int i = 0; i < numString.Length; i++)
            {
                sum += numString[i]-'0';
            }
            Console.WriteLine(sum);

            // string conversions
            int num = 12345;
            string numStr = num.ToString();
            int num2 = Convert.ToInt32(numStr);
            numStr = Convert.ToString(num2);
            DateTime myBirthday = Convert.ToDateTime("13/12/2000");
            Console.WriteLine(myBirthday.DayOfWeek);
            Console.WriteLine(myBirthday.ToString("R"));
            Random rnd = new Random();
            for (int i = 0; i < 10; i++)
            {
            
                Console.WriteLine(rnd.Next(1, 100)); // random number between 1 and 99 inclusive

            }

        }
    }
}
