try
{
    Console.WriteLine("Введите число");
    int x = int.Parse(Console.ReadLine());
}
catch
{
    Console.WriteLine("Возникло исключение");
}
finally
{
    Console.WriteLine("Финальный блок");
}