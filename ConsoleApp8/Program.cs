Console.WriteLine("Введите актуальный курс доллара");
double a = Convert.ToDouble(Console.ReadLine());
double b = 5;
double c = 0;
int s = 120;
do
{
    c = b * a;
    Console.WriteLine(b + " Долларов = " + c + " Рублей");
    Console.WriteLine("___________________________________________");
    b += 5;
}
while (b <= s);