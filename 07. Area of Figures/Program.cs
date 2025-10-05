string shape = Console.ReadLine();

if (shape == "square")
{
    double sideA = double.Parse(Console.ReadLine());
    double area = sideA * sideA;
    Console.WriteLine($"{area:f3}");
}
else if (shape == "rectangle")
{
    double sideA = double.Parse(Console.ReadLine());
    double sideB = double.Parse(Console.ReadLine());
    Console.WriteLine($"{sideA * sideB:f3}");
}
else if (shape == "circle")
{
    double radius = double.Parse(Console.ReadLine());
    double area = Math.PI * (radius * radius);
    Console.WriteLine($"{area:f3}");
}
else if (shape == "triangle")
{
    double sideA = double.Parse(Console.ReadLine());
    double heihght = double.Parse(Console.ReadLine());
    Console.WriteLine($"{(sideA * heihght) / 2:f3}");
}