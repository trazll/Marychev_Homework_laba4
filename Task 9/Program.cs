List<string> comp = new List<string> { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
List<string> roles = new List<string> { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
for (int i = 0; i < comp.Count; i++)
{
    Console.WriteLine($"{roles[i]}: {comp[i]}");
}