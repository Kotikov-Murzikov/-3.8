
Console.Write("Введите серийный номер билета: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = y - 1642;
double u;
u = o/15;
double p = Math.Round(u, 0);

if (y > 1642 & y < 1944) 
{
    Console.WriteLine($"Ваше место находится в ряду {p}.");
}
else
{
    Console.WriteLine($"Извините, в зале нет места с таким серийным номером.");
}