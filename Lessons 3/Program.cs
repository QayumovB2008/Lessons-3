Console.Write("Your age: ");
int age = int.Parse(Console.ReadLine()!);
if (age < 7)
{
    Console.WriteLine("Free");
}
else if (age >= 7 && age <= 17)
{
    Console.WriteLine("Child ticket");
}
else
{
    Console.WriteLine("Adult ticket");
}
