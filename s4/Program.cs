/* using System;

// === Точка входа ===

// Создаем конкретные фигуры
Rectangle rect = new Rectangle(5, 4);
Square square = new Square(5);
Circle circle = new Circle(5);

// ПОЛИМОРФИЗМ В ДЕЙСТВИИ:
// Мы можем положить все разные фигуры в один общий список типа Figure!
Figure[] myFigures = { rect, square, circle };

Console.WriteLine("=== ВЫВОД ФИГУР ===");
foreach (Figure fig in myFigures)
{
    // C# сам понимает, чью именно формулу площади нужно вызвать!
    Console.WriteLine(fig.ToString());
}


// ==========================================
// 1. БАЗОВЫЙ АБСТРАКТНЫЙ КЛАСС
// ==========================================
// Первичный конструктор (type): фишка новых версий C#
internal abstract class Figure(string type)
{
    // Свойство только для чтения. Задается при создании.
    public string Type { get; } = type;

    // Абстрактное свойство. У него нет тела.
    // Наследники ОБЯЗАНЫ его переопределить с помощью override.
    public abstract double Area { get; }

    // Переопределяем стандартный метод ToString(), чтобы красиво выводить текст
    public override string ToString()
    {
        return $"{Type} площадью {Area}";
    }
}

// ==========================================
// 2. НАСЛЕДНИКИ (Конкретные классы)
// ==========================================

// Круг наследуется от Figure. Мы передаем строку "Круг" в базовый класс.
internal class Circle(double radius) : Figure("Круг")
{
    // Переопределяем площадь по формуле PI * R^2
    public override double Area => Math.PI * radius * radius;
}

// Прямоугольник. Принимает высоту и ширину.
internal class Rectangle(double height, double width, string type = "Прямоугольник") : Figure(type)
{
    // Формула площади прямоугольника
    public override double Area => width * height;
}

// Квадрат - это частный случай прямоугольника!
// Поэтому он наследуется от Rectangle, а не от Figure.
internal class Square(double size) : Rectangle(size, size, "Квадрат")
{
    // ВНИМАНИЕ: Здесь вообще нет тела класса!
    // Квадрат просто передает свою сторону "size" два раза (как ширину и высоту)
    // в базовый класс Rectangle, и тот сам считает площадь.
}
*/
/* using System;
using System.Collections.Generic;
using System.Text;

// === ТОЧКА ВХОДА ===

// Создаем матрицу СТРОК (T = string) размером 3х3
Matrix<string> myMatrix = new Matrix<string>(3, 3, new StringMatrixCheckEmpty());

// Записываем данные только в 3 ячейки. Остальные 6 ячеек в памяти НЕ ХРАНЯТСЯ!
myMatrix[0, 0] = "Привет";
myMatrix[1, 1] = "из";
myMatrix[2, 2] = "Матрицы";

Console.WriteLine("=== ВЫВОД РАЗРЕЖЕННОЙ МАТРИЦЫ ===");
Console.WriteLine(myMatrix.ToString());


// ==========================================
// 1. ИНТЕРФЕЙС И КЛАСС ДЛЯ ПУСТЫХ ЭЛЕМЕНТОВ
// ==========================================
// Зачем это нужно? Если ячейка пустая, мы должны что-то вернуть.
// Для чисел это "0", для строк это "-" или null. Интерфейс решает эту проблему.
public interface IMatrixCheckEmpty<T>
{
    T GetEmptyElement();
    bool CheckEmptyElement(T element);
}

// Реализация для строк
public class StringMatrixCheckEmpty : IMatrixCheckEmpty<string>
{
    // Если ячейка пустая, возвращаем прочерк
    public string GetEmptyElement() => "-";

    public bool CheckEmptyElement(string element) => element == "-" || element == null;
}

// ==========================================
// 2. ОБОБЩЕННЫЙ КЛАСС МАТРИЦЫ <T>
// ==========================================
public class Matrix<T>
{
    // Словарь, где ключ - это кортеж координат (x, y), а значение - наши данные типа T
    private readonly Dictionary<(int x, int y), T> _matrix = new Dictionary<(int x, int y), T>();

    private readonly int _maxX;
    private readonly int _maxY;
    private readonly IMatrixCheckEmpty<T> _checkEmpty;

    // Конструктор
    public Matrix(int maxX, int maxY, IMatrixCheckEmpty<T> checkEmpty)
    {
        _maxX = maxX;
        _maxY = maxY;
        _checkEmpty = checkEmpty;
    }

    // ИНДЕКСАТОР: Позволяет обращаться к объекту как к массиву: myMatrix[x, y]
    public T this[int x, int y]
    {
        get
        {
            if (x < 0 || x >= _maxX || y < 0 || y >= _maxY)
                throw new ArgumentOutOfRangeException("Координаты выходят за границы!");

            // Если элемент есть в словаре - возвращаем его. Иначе возвращаем "пустой" элемент.
            if (_matrix.TryGetValue((x, y), out T element))
                return element;
            else
                return _checkEmpty.GetEmptyElement();
        }
        set
        {
            if (x < 0 || x >= _maxX || y < 0 || y >= _maxY)
                throw new ArgumentOutOfRangeException("Координаты выходят за границы!");

            // Сохраняем значение в словарь
            _matrix[(x, y)] = value;
        }
    }

    // Переопределение ToString для красивого вывода с помощью StringBuilder
    public override string ToString()
    {
        StringBuilder b = new StringBuilder();
        for (int j = 0; j < _maxY; j++)
        {
            b.Append("|");
            for (int i = 0; i < _maxX; i++)
            {
                // Читаем через наш индексатор this[i, j]
                string cell = _checkEmpty.CheckEmptyElement(this[i, j]) ? "-" : this[i, j].ToString();
                b.Append($" {cell, -10} |"); // -10 для выравнивания колонок
            }
            b.AppendLine();
        }
        return b.ToString();
    }
}
*/

using System;
using System.Collections;
using System.Collections.Generic;

// === ТОЧКА ВХОДА ===

Rectangle rect = new Rectangle(5, 4);   // Площадь 20
Square square = new Square(5);          // Площадь 25
Circle circle = new Circle(5);          // Площадь ~78.5

Console.WriteLine("=== 1. ТЕСТИРУЕМ СВЯЗНЫЙ СПИСОК И СОРТИРОВКУ ===");
SimpleList<Figure> list = new SimpleList<Figure>();
list.Add(circle);
list.Add(rect);
list.Add(square);

Console.WriteLine("Перед сортировкой:");
foreach (var f in list) Console.WriteLine(f.ToString());

list.Sort(); // Магия! C# сам поймет, что сортировать надо по площади

Console.WriteLine("\nПосле сортировки (по возрастанию площади):");
foreach (var f in list) Console.WriteLine(f.ToString());


Console.WriteLine("\n=== 2. ТЕСТИРУЕМ СТЕК (LIFO) ===");
SimpleStack<Figure> stack = new SimpleStack<Figure>();
stack.Push(rect);
stack.Push(square);
stack.Push(circle); // Круг положили последним, значит он должен выйти первым!

while (stack.Count > 0)
{
    Figure f = stack.Pop();
    Console.WriteLine($"Извлекли из стека: {f.ToString()}");
}


// ==========================================
// ФИГУРЫ (с интерфейсом IComparable)
// ==========================================
internal abstract class Figure(string type) : IComparable
{
    public string Type { get; } = type;
    public abstract double Area { get; }

    public override string ToString() => $"{Type} площадью {Area:F2}";

    // ТО САМОЕ ПРАВИЛО СРАВНЕНИЯ! Сравниваем фигуры по их Area (Площади)
    public int CompareTo(object? obj)
    {
        if (obj is Figure other)
            return Area.CompareTo(other.Area);
        throw new ArgumentException("Объект не является фигурой");
    }
}

internal class Circle(double radius) : Figure("Круг")
{
    public override double Area => Math.PI * radius * radius;
}

internal class Rectangle(double height, double width, string type = "Прямоугольник") : Figure(type)
{
    public override double Area => width * height;
}

internal class Square(double size) : Rectangle(size, size, "Квадрат") { }


// ==========================================
// УЗЕЛ СПИСКА (Матрешка)
// ==========================================
public class SimpleListItem<T>(T data)
{
    public T Data { get; set; } = data;
    public SimpleListItem<T>? Next { get; set; } // Ссылка на следующий элемент
}

// ==========================================
// СВЯЗНЫЙ СПИСОК (SimpleList)
// ==========================================
public class SimpleList<T> : IEnumerable<T> where T : IComparable
{
    protected SimpleListItem<T>? first;
    protected SimpleListItem<T>? last;
    public int Count { get; protected set; }

    // Добавление в конец
    public void Add(T element)
    {
        var newItem = new SimpleListItem<T>(element);
        Count++;
        if (last is null)
        {
            first = newItem;
            last = newItem;
        }
        else
        {
            last.Next = newItem;
            last = newItem;
        }
    }

    public SimpleListItem<T> GetItem(int number)
    {
        if (number < 0 || number >= Count) throw new IndexOutOfRangeException();
        var current = first;
        for (int i = 0; i < number; i++) current = current!.Next;
        return current!;
    }

    public T Get(int number) => GetItem(number).Data;

    // СОРТИРОВКА (QuickSort)
    public void Sort() => Sort(0, Count - 1);

    private void Sort(int low, int high)
    {
        int i = low;
        int j = high;
        T x = Get((low + high) / 2); // Опорный элемент
        do
        {
            while (Get(i).CompareTo(x) < 0) ++i;
            while (Get(j).CompareTo(x) > 0) --j;
            if (i <= j)
            {
                Swap(i, j);
                i++; j--;
            }
        } while (i <= j);
        if (low < j) Sort(low, j);
        if (i < high) Sort(i, high);
    }

    private void Swap(int i, int j)
    {
        var ci = GetItem(i);
        var cj = GetItem(j);
        // Современный обмен значений через кортежи
        (ci.Data, cj.Data) = (cj.Data, ci.Data);
    }

    // Методы для работы цикла foreach
    public IEnumerator<T> GetEnumerator()
    {
        var current = first;
        while (current is not null)
        {
            yield return current.Data;
            current = current.Next;
        }
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// ==========================================
// СТЕК НА БАЗЕ СПИСКА (SimpleStack)
// ==========================================
class SimpleStack<T> : SimpleList<T> where T : IComparable
{
    public void Push(T element) => Add(element);

    public T Pop()
    {
        if (Count == 0) return default!;

        T result;
        if (Count == 1)
        {
            result = first!.Data;
            first = null;
            last = null;
        }
        else
        {
            var newLast = GetItem(Count - 2); // Находим предпоследний элемент
            result = newLast.Next!.Data;
            last = newLast;
            newLast.Next = null;
        }
        Count--;
        return result;
    }
}
