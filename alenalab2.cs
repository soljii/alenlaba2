
Console.Write("Введите число A: ");
double A = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число B: ");
double B = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число C: ");
double C = Convert.ToDouble(Console.ReadLine());
int i = 0;
if (A > 0) i++;
if (B > 0) i++;
if (C > 0) i++;
Console.WriteLine($"Положительных чисел {i}");

