List<string> invent = new List<string> { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
for (int i = 0; i < invent.Count; i++)
{
    if (invent[i] == "Ласточка")
    {
        invent[i] = "Кошка";
    }
}
foreach (var i in invent)
{
    Console.WriteLine(i);
}