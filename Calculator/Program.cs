// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("First number");

//This is a string
double firstNumber = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Second Number");
double secondNumber = Convert.ToDouble(Console.ReadLine());


double result = firstNumber + secondNumber;

Console.WriteLine("The addition of both numbers is {0}",result);
Console.ReadKey();
