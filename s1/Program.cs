using System;
using System.Collections.Generic;
using System.Linq; // Обязательно для LINQ!

Console.Write("Введите количество участников: ");
int n = int.Parse(Console.ReadLine());

// Вместо двух массивов создаем ОДИН список объектов Participant
List<Participant> participants = new List<Participant>();

// ЭТАП 1: Ввод данных
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Участник #{i + 1}");
    Console.Write("Команда: ");
    string team = Console.ReadLine();

    Console.Write("Средняя скорость (км/ч): ");
    double speed = double.Parse(Console.ReadLine());

    // Создаем объект и добавляем в список
    participants.Add(new Participant(team, speed));
    Console.WriteLine();
}

// ЭТАП 2: Статистика (Используем LINQ вместо длинных циклов for)
Console.WriteLine("--- СТАТИСТИКА КВАЛИФИКАЦИИ ---");

// .Average, .MaxBy, .MinBy - это методы LINQ.
// То, что в скобках (p => p.Speed) - это Лямбда-выражение!
double averageSpeed = participants.Average(p => p.Speed);
Participant leader = participants.MaxBy(p => p.Speed);
Participant slowest = participants.MinBy(p => p.Speed);

Console.WriteLine($"Средняя скорость: {averageSpeed:F2} км/ч");
Console.WriteLine($"Лидер: {leader.Team} ({leader.Speed:F2} км/ч)");
Console.WriteLine($"Самый медленный: {slowest.Team} ({slowest.Speed:F2} км/ч)");
Console.WriteLine($"Разница темпа: {leader.Speed - slowest.Speed:F2} км/ч\n");

// ЭТАП 4: Сортировка (Вместо BubbleSort используем LINQ)
Console.WriteLine("--- ИТОГОВЫЙ ПРОТОКОЛ КВАЛИФИКАЦИИ ---");
// OrderByDescending сортирует по убыванию.
var sortedParticipants = participants.OrderByDescending(p => p.Speed).ToList();

for (int i = 0; i < sortedParticipants.Count; i++)
{
    // Форматированный вывод как просили в методичке
    Console.WriteLine($"| {i + 1,2} | {sortedParticipants[i].Team,-20} | {sortedParticipants[i].Speed,10:F2} |");
}
Console.WriteLine();

// ЭТАП 5: Фильтр по скорости (Используем Where)
Console.Write("Введите минимальную скорость для отбора (км/ч): ");
double minSpeed = double.Parse(Console.ReadLine());

// Where отбирает только те элементы, для которых условие = true
var filtered = participants.Where(p => p.Speed >= minSpeed).ToList();

Console.WriteLine($"Команды со скоростью >= {minSpeed:F2} км/ч:");
foreach (var p in filtered)
{
    Console.WriteLine($"- {p.Team} ({p.Speed:F2} км/ч)");
}
Console.WriteLine($"Отобрано команд: {filtered.Count}");
// Это наш пользовательский тип данных
public class Participant
{
    // Свойства (Properties). Заменяют публичные переменные для безопасности.
    public string Team { get; set; }
    public double Speed { get; set; }

    // Конструктор: инструкция, как создавать объект
    public Participant(string team, double speed)
    {
        Team = team;
        Speed = speed;
    }
}
