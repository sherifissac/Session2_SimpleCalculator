namespace Session2_SimpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1, num2;
            Console.WriteLine("Please Enter 1st number : ");
            string firstNum = Console.ReadLine();
            //validate user Input
            if (!double.TryParse(firstNum, out num1))
            {
                Console.WriteLine("Entry is Not a valid Number ");
            }
            else
            {
                num1 = double.Parse(firstNum);
            }

            Console.WriteLine("Please Enter 2nd number : ");
            string secondNum = Console.ReadLine();
            //validate user Input
            if (!double.TryParse(secondNum, out num2))
            {
                Console.WriteLine("Entry is Not a valid Number ");
            }
            else
            {
                num2 = double.Parse(secondNum);
            }

            Console.WriteLine("Please Enter mathematical operation (+, -, *, or /) : ");
            char operation = char.Parse(Console.ReadLine());

            switch (operation)
            {
                case '+':
                    Console.WriteLine("Result : " + (num1 + num2));
                    break;
                case '-':
                    Console.WriteLine("Result : " + (num1 - num2));
                    break;
                case '*':
                    Console.WriteLine("Result : " + (num1 * num2));
                    break;
                case '/':
                    if (num2 != 0)
                    {
                        Console.WriteLine("Result : " + (num1 / num2));
                    }
                    else
                    {
                        Console.WriteLine("Div by Zero Error");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid mathematical operation");
                    break;
            }

            //Note : Tryparse method explained in Book "C#10.0 All in One for Dummies". 
        }
    }
}
