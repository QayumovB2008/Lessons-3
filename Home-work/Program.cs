Console.Write("Price: ");
double price = double.Parse(Console.ReadLine()!);

Console.Write("Count: ");
int count = int.Parse(Console.ReadLine()!);

Console.Write("Pay with (1 or 2): ");
int pay = int.Parse(Console.ReadLine()!);

if (count <= 0)
{
    Console.WriteLine("Wroung count ");
}
else
{
    double total = price * count;
    double discount = 0;
    if (total > 500)
        discount = total / 10;
    double toPay = total - discount;
    string payment = "";
    switch (pay)
    {
        case 1:
            payment = "Cash"; break;
        case 2:
            payment = "Card"; break;
    }
    Console.WriteLine("Total: " + total.ToString("F2"));
    Console.WriteLine("Discount: " + discount.ToString("F2"));
    Console.WriteLine("To pay: " + toPay.ToString("F2"));
    Console.WriteLine("Payment: " + payment);
}

