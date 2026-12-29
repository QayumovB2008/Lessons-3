Console.Write("First number: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Sign: ");
string sign = Console.ReadLine()!;

Console.Write("Second number: ");
double b = double.Parse(Console.ReadLine()!);
switch (sign)
{
    case "+":
        Console.WriteLine($"Result: {a + b}"); break;
    case "-":
        Console.WriteLine($"Result: {a - b}"); break;
    case "*":
        Console.WriteLine($"Result: {a * b}"); break;
    case "/":
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by 0");
        }
        else
        {
            Console.WriteLine($"Result: {a / b}");
        }
        break;
    default:
        Console.WriteLine("Wrong sign"); break;

}


