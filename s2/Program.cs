using System;
/*
// 1. Наша тестовая матрица (Рисунок 1 из методички)
int[,] matrixCOO = {
    { 1, 0, 0, 0, 0, 1 },
    { 0, 2, 0, 0, 0, 0 },
    { 3, 0, 0, 0, 0, 0 },
    { 0, 0, 0, 0, 0, 4 },
    { 0, 0, 5, 0, 0, 0 }
};

Console.WriteLine("=== АНАЛИЗ МАТРИЦЫ COO ===");

// Вызываем наш современный метод. Он возвращает сразу 3 массива в одной переменной!
var sparseData = DenseToCOO(matrixCOO);

Console.WriteLine("Массивы COO:");
Console.WriteLine($"Row:    [{string.Join(", ", sparseData.Rows)}]");
Console.WriteLine($"Column: [{string.Join(", ", sparseData.Columns)}]");
Console.WriteLine($"Data:   [{string.Join(", ", sparseData.Values)}]");

Console.WriteLine($"\nЭффективно ли хранение? {IsCooEffective(matrixCOO)}");


// ==========================================
// ФУНКЦИИ (Пишем в самом низу файла)
// ==========================================

// ВАЖНО: Преподаватель использовал "out int[] row...",
// но в современном C# принято возвращать Кортеж (Tuple)
static (int[] Rows, int[] Columns, int[] Values) DenseToCOO(int[,] dense)
{
    int rowsCount = dense.GetLength(0); // Количество строк
    int colsCount = dense.GetLength(1); // Количество столбцов

    // Сначала посчитаем, сколько вообще ненулевых элементов
    int nonZeroCount = 0;
    for (int i = 0; i < rowsCount; i++)
    {
        for (int j = 0; j < colsCount; j++)
        {
            if (dense[i, j] != 0) nonZeroCount++;
        }
    }

    // Создаем три массива нужного размера
    int[] rowArr = new int[nonZeroCount];
    int[] colArr = new int[nonZeroCount];
    int[] dataArr = new int[nonZeroCount];

    // Второй раз проходим по матрице и уже записываем координаты
    int index = 0;
    for (int i = 0; i < rowsCount; i++)
    {
        for (int j = 0; j < colsCount; j++)
        {
            if (dense[i, j] != 0)
            {
                rowArr[index] = i;      // Записываем строку
                colArr[index] = j;      // Записываем столбец
                dataArr[index] = dense[i, j]; // Записываем само число
                index++;
            }
        }
    }

    // Возвращаем все три массива разом (это и есть Кортеж)
    return (rowArr, colArr, dataArr);
}

// Проверка эффективности (формула N*3 < R*C)
static bool IsCooEffective(int[,] dense)
{
    int r = dense.GetLength(0);
    int c = dense.GetLength(1);

    int n = 0;
    foreach (var item in dense)
    {
        if (item != 0) n++; // Быстрый способ посчитать ненулевые элементы
    }

    return (n * 3) < (r * c);
}
/*using System;

// Тестовая матрица LIL из методички (4 строки х 6 столбцов)
int[,] matrixLIL = {
    { 0, 1, 0, 2, 0, 0 },
    { 0, 0, 0, 0, 0, 3 },
    { 4, 0, 5, 0, 0, 0 },
    { 0, 0, 0, 6, 0, 0 }
};

Console.WriteLine("=== АНАЛИЗ МАТРИЦЫ LIL ===");

var lilData = DenseToLIL(matrixLIL);

// Выводим результат (проходимся по всем "ящикам")
for (int i = 0; i < lilData.Columns.Length; i++)
{
    // string.Join красиво склеивает элементы массива через запятую
    string cols = string.Join(", ", lilData.Columns[i]);
    string vals = string.Join(", ", lilData.Values[i]);

    Console.WriteLine($"Строка {i}: Столбцы [{cols}], Значения [{vals}]");
}


// ==========================================
// ФУНКЦИИ
// ==========================================

static (int[][] Columns, int[][] Values) DenseToLIL(int[,] dense)
{
    int rowsCount = dense.GetLength(0);
    int colsCount = dense.GetLength(1);

    // Инициализируем "комод" (массив массивов)
    int[][] colsArr = new int[rowsCount][];
    int[][] dataArr = new int[rowsCount][];

    for (int i = 0; i < rowsCount; i++)
    {
        // 1. Сначала считаем, сколько элементов в текущей строке.
        // Нам нужно знать размер "ящика", так как массивы в C# фиксированной длины.
        int countInRow = 0;
        for (int j = 0; j < colsCount; j++)
        {
            if (dense[i, j] != 0) countInRow++;
        }

        // 2. Создаем маленькие массивы строго под размер найденных элементов
        colsArr[i] = new int[countInRow];
        dataArr[i] = new int[countInRow];

        // 3. Заполняем эти массивы
        int index = 0;
        for (int j = 0; j < colsCount; j++)
        {
            if (dense[i, j] != 0)
            {
                colsArr[i][index] = j;           // Запоминаем столбец
                dataArr[i][index] = dense[i, j]; // Запоминаем значение
                index++;
            }
        }
    }

    return (colsArr, dataArr);
}
*/

// Тестовая матрица CSR из методички (Рисунок 3: 7 строк х 5 столбцов)
int[,] matrixCSR = {
    { 8, 0, 2, 0, 0 },
    { 0, 0, 5, 0, 0 },
    { 0, 0, 0, 0, 0 },
    { 0, 0, 0, 0, 0 },
    { 0, 0, 7, 1, 2 },
    { 0, 0, 0, 0, 0 },
    { 0, 0, 0, 9, 0 }
};

Console.WriteLine("=== АНАЛИЗ МАТРИЦЫ CSR ===");

var csrData = DenseToCSR(matrixCSR);

Console.WriteLine("Массивы CSR:");
Console.WriteLine($"Data:          [{string.Join(", ", csrData.Data)}]");
Console.WriteLine($"Indices:       [{string.Join(", ", csrData.Indices)}]");
Console.WriteLine($"IndexPointers: [{string.Join(", ", csrData.IndexPointers)}]");

Console.WriteLine($"\nЭффективно ли хранение? {IsCsrEffective(matrixCSR)}");

// ==========================================
// ФУНКЦИИ
// ==========================================

static (int[] Data, int[] Indices, int[] IndexPointers) DenseToCSR(int[,] dense)
{
    int rowsCount = dense.GetLength(0);
    int colsCount = dense.GetLength(1);

    // Считаем общее число ненулевых элементов
    int nonZeroCount = 0;
    foreach (var item in dense)
    {
        if (item != 0) nonZeroCount++;
    }

    // Создаем три массива
    int[] dataArr = new int[nonZeroCount];
    int[] indicesArr = new int[nonZeroCount];

    // Массив указателей всегда на 1 больше, чем количество строк!
    int[] ipArr = new int[rowsCount + 1];

    int index = 0; // Сквозной счетчик для массивов Data и Indices

    for (int i = 0; i < rowsCount; i++)
    {
        // 1. Записываем в Оглавление, где начинается текущая строка
        ipArr[i] = index;

        // 2. Ищем элементы в строке
        for (int j = 0; j < colsCount; j++)
        {
            if (dense[i, j] != 0)
            {
                dataArr[index] = dense[i, j]; // Записываем значение
                indicesArr[index] = j;        // Записываем столбец
                index++;                      // Двигаем счетчик
            }
        }
    }

    // 3. Последний элемент Оглавления должен указывать на общее количество элементов
    ipArr[rowsCount] = nonZeroCount;

    return (dataArr, indicesArr, ipArr);
}

// Проверка эффективности (формула 2N + R + 1 < R * C)
static bool IsCsrEffective(int[,] dense)
{
    int r = dense.GetLength(0);
    int c = dense.GetLength(1);

    int n = 0;
    foreach (var item in dense) if (item != 0) n++;

    return (2 * n + r + 1) < (r * c);
}
