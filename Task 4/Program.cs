int[] numbers = [1, 2, 3, 4, 5];
int chet = 0;
int nechet = 0;
foreach (int i in numbers)
{
    if (i % 2 == 0)
    {
        chet++;
    }
    else
    {
        nechet++;
    }
}
Console.WriteLine($"Четных чисел: {chet}");
Console.WriteLine($"Нечетных чисел: {nechet}");