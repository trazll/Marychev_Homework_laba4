string[] results = ["win", "loss", "win", "win", "loss"];
int win = 0;
int loss = 0;

foreach (string i in results)
{
    if (i == "win")
    {
        win++;
    }
    else if (i == "loss")
    {
        loss++;
    }
}
Console.WriteLine($"{win} победы и {loss} поражения");