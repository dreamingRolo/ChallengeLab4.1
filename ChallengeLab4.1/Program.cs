/*If number contains 3
Write a method that checks if given number (positive integer) contains digit 3. 
Do not convert number to other type. Do not use built-in functions like Contains(), 
StartsWith(), etc.
Expected input and output
IfNumberContains3(7201432) → true IfNumberContains3(87501) → false
*/

class Program
{
    static bool ContainsThree(int userNumber)
    {
        while (userNumber > 0)
        {
            int lastDigit = userNumber % 10;
            if (lastDigit == 3)
                return true;
            userNumber /= 10;
        }
        return false;

    }


    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number");
        int userNumber = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine(ContainsThree(userNumber));
    }
}

