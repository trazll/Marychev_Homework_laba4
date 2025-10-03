int[] times = [120, 95, 110, 105, 100];
int a = times[0];
foreach (int i in times)
{
    if (i < a)
    {
        a = i;
    }
}
Console.WriteLine($"Самое быстрое время: {a} секунд");