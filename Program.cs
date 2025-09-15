Console.WriteLine("ввдите a");
double a  = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ввдите b");
double b = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ввдите c");
double c = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ввдите d");
double d = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ввдите e");
double e = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ввдите f");
double f = Convert.ToDouble(Console.ReadLine());
double p = (a+b+c)/2;
double S2 = Math.Sqrt(p*(p-a)*(p-b)*(p-c));
double p1 = (d+e+f)/2;
double S3 = Math.Sqrt(p1*(p1-d)*(p1-e)*(p1-f));
if (S2 == S3)
{
    Console.WriteLine("равны");
}
else
{
    Console.WriteLine("не равны");
}
