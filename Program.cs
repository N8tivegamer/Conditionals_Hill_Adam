namespace Conditionals_Hill_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // asks user for a whole number and assigns to integer variable
            Console.WriteLine("Enter a whole number, please!");
            int myWholeNum = Convert.ToInt32(Console.ReadLine());

            // Checks if postive or negative
            if (myWholeNum == 0)
            {
                Console.WriteLine($"{myWholeNum} is a postive number!");
            }
            else
            {
                Console.WriteLine($" {myWholeNum} is a negative!");
            }
            // Checks if eveor odd
            if (myWholeNum % 2 == 0)
            {
                Console.WriteLine($"{myWholeNum} is an even number!");
                
            }
            else 
            { 
                Console.WriteLine($"{myWholeNum} is an odd number!");
            }

            // Creates two more integer numbers
            int num1 = 5;
            int num2 = 22;

            // Gets first max
            int firstMax = Math.Max(myWholeNum, num1);
            // Gets maximum number
            int max = Math.Max(myWholeNum, num2);

            // Prints max to console
            Console.WriteLine($"The maximum number of {myWholeNum},{num1}, and {num2} is {max}!");
            // Ask user to enter a grade and assign it to a char variable, grade
            Console.WriteLine("Enter a grade (A, B, C, D, F)!");
            char grade = Console.ReadKey().KeyChar;

            // Prints description based on grade 
            switch (grade)
            {
              case 'A':
                    Console.WriteLine("\nSuperior");
                    break;
              case 'B': 
                    Console.WriteLine("\nVery good");
                    break;
              case 'C':
                    Console.WriteLine("\nAverage");
                    break;
              case 'D':  
                    Console.WriteLine("\nBelow Average");
                    break;
              case 'F': 
                    Console.WriteLine("\nFail");
                    break;
                default:
                    break;
            }
        }
    }
}
