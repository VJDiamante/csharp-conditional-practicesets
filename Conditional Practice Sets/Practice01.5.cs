Console.WriteLine("Enter; 'A' for Area, 'P' for Perimeter, or 'X' for Exit: ");
char choice = Convert.ToChar(Console.ReadLine());

switch (choice)
{
    case 'A':
    case 'a':
        Console.Write("Enter radius: ");
        double aRad = Convert.ToDouble(Console.ReadLine());
        double area = Convert.ToDouble(3.1416 * aRad * aRad);
        Console.WriteLine(area);
        break;
    case 'P':
    case 'p':
        Console.Write("Enter radius: ");
        double pRad = Convert.ToDouble(Console.ReadLine());
        double Perimeter = Convert.ToDouble(3.1416 * pRad * 2);
        Console.WriteLine(Perimeter);
        break;
    case 'X':
    case 'x':
        Console.WriteLine("Exiting...");
        break;
}