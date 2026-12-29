Console.Write("Name: ");
string name = Console.ReadLine()!;

Console.Write("Password: ");
string password = Console.ReadLine()!;

if (name == "admin" && password == "1234")
{
    Console.WriteLine("Welcome");
}
else
{
    Console.WriteLine("Wrong name or password");
}
