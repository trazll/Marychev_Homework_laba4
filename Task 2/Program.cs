int[] numbers = [10, 20, 15, 30, 25];
int total = 0;
foreach (int i in numbers)
{
    total += i;
}

Console.WriteLine($"Общее количество очков: {total}");