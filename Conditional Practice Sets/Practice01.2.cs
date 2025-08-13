Console.WriteLine("Enter a positive or negative number: ");
int num = Convert.ToInt32(Console.ReadLine());

if (num > 0)
{
    Console.WriteLine("The number " + num + " is positive.");
}
else
{
    Console.WriteLine("The number " + num + " is negative.");
}