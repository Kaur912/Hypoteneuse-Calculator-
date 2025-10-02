// See https://aka.ms/new-console-template for more information
//Hypotenuese calculator

Console.WriteLine("Enter first side of the triangele: ");
int a = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter second number: ");
int b = Convert.ToInt32(Console.ReadLine());

int c = (a * a) + (b * b);

double d = Math.Sqrt(c);

Console.WriteLine($"The hypoteneuse is :{d}");
