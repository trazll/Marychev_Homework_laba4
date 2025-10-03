int[] numbers = [1, 3, 7, 2, 5];
int max = numbers[0];
for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
}
Console.WriteLine($"Максимальный элемент: {max}");