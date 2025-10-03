int[] numbers = [15, 20, 25, 30, 10];
int total = 0;
foreach (int i in numbers)
{
    total += i;
}
int avg = total / numbers.Length;
Console.WriteLine($"Среднее количество очков: {avg}");