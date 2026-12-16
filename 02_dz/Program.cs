
int[] array1 = ReadIntArray();
PrintArray("Array : ", array1);

int evenCount = 0;
int oddCount = 0;
int uniqueCount = 0;

for (int i = 0; i < array1.Length; i++)
{
    if (array1[i] % 2 == 0)
        evenCount++;
    else
        oddCount++;

    int count = 0;
    for (int j = 0; j < array1.Length; j++)
    {
        if (array1[i] == array1[j])
            count++;
    }

    if (count == 1)
        uniqueCount++;
}

Console.WriteLine($"Even elements : {evenCount}");
Console.WriteLine($"Odd elements : {oddCount}");
Console.WriteLine($"Unique elements : {uniqueCount}");
Console.WriteLine();



int[] array2 = ReadIntArray();
PrintArray("Array : ", array2);

Console.Write("Enter number : ");
int number = int.Parse(Console.ReadLine()!);

int lessCount = 0;
for (int i = 0; i < array2.Length; i++)
{
    if (array2[i] < number)
        lessCount++;
}

Console.WriteLine($"Elements less than {number} : {lessCount}");
Console.WriteLine();



int[] A = new int[5];
double[,] B = new double[3, 4];

for (int i = 0; i < A.Length; i++)
{
    Console.Write($"A[{i}] = ");
    A[i] = int.Parse(Console.ReadLine()!);
}

Random random = new Random();

for (int i = 0; i < B.GetLength(0); i++)
{
    for (int j = 0; j < B.GetLength(1); j++)
    {
        B[i, j] = Math.Round(random.Next(1, 10) + random.NextDouble(), 2);
    }
}

PrintArray("Array A : ", A);
PrintDoubleMatrix("Array B : ", B);

double min = A[0];
double max = A[0];
double sum = 0;
double product = 1;
int evenSumA = 0;
double oddColumnsSumB = 0;

for (int i = 0; i < A.Length; i++)
{
    if (A[i] < min)
        min = A[i];
    if (A[i] > max)
        max = A[i];

    sum += A[i];
    product *= A[i];

    if (A[i] % 2 == 0)
        evenSumA += A[i];
}

for (int i = 0; i < B.GetLength(0); i++)
{
    for (int j = 0; j < B.GetLength(1); j++)
    {
        if (B[i, j] < min)
            min = B[i, j];
        if (B[i, j] > max)
            max = B[i, j];

        sum += B[i, j];
        product *= B[i, j];

        if (j % 2 == 0)
            oddColumnsSumB += B[i, j];
    }
}

Console.WriteLine($"Common minimum : {min:F2}");
Console.WriteLine($"Common maximum : {max:F2}");
Console.WriteLine($"Common sum : {sum:F2}");
Console.WriteLine($"Common product : {product:F2}");
Console.WriteLine($"Sum of even elements A : {evenSumA}");
Console.WriteLine($"Sum of odd columns B : {oddColumnsSumB:F2}");
Console.WriteLine();



const int size = 5;
int[,] array4 = new int[size, size];
Random random4 = new Random();

int min4 = 0;
int max4 = 0;
int minIndex4 = 0;
int maxIndex4 = 0;
int index4 = 0;

for (int i = 0; i < array4.GetLength(0); i++)
{
    for (int j = 0; j < array4.GetLength(1); j++)
    {
        array4[i, j] = random4.Next(-100, 101);

        if (index4 == 0)
        {
            min4 = array4[i, j];
            max4 = array4[i, j];
        }

        if (array4[i, j] < min4)
        {
            min4 = array4[i, j];
            minIndex4 = index4;
        }

        if (array4[i, j] > max4)
        {
            max4 = array4[i, j];
            maxIndex4 = index4;
        }

        index4++;
    }
}

PrintMatrix("Array 5 x 5 : ", array4);

int firstIndex4;
int lastIndex4;

if (minIndex4 < maxIndex4)
{
    firstIndex4 = minIndex4;
    lastIndex4 = maxIndex4;
}
else
{
    firstIndex4 = maxIndex4;
    lastIndex4 = minIndex4;
}

int betweenSum4 = 0;
for (int i = firstIndex4 + 1; i < lastIndex4; i++)
{
    int row = i / size;
    int column = i % size;
    betweenSum4 += array4[row, column];
}

Console.WriteLine($"Minimum : {min4}");
Console.WriteLine($"Maximum : {max4}");
Console.WriteLine($"Sum between minimum and maximum : {betweenSum4}");
Console.WriteLine();


int[] array5 = ReadIntArray();
PrintArray("Array : ", array5);

int min5 = array5[0];
for (int i = 1; i < array5.Length; i++)
{
    if (array5[i] < min5)
        min5 = array5[i];
}

int differentByFiveCount = 0;
for (int i = 0; i < array5.Length; i++)
{
    if (array5[i] - min5 == 5 || min5 - array5[i] == 5)
        differentByFiveCount++;
}

Console.WriteLine($"Minimum : {min5}");
Console.WriteLine($"Elements different from minimum by 5 : {differentByFiveCount}");

int[] ReadIntArray()
{
    Console.Write("Enter array size : ");
    int size = int.Parse(Console.ReadLine()!);
    int[] array = new int[size];

    for (int i = 0; i < array.Length; i++)
    {
        Console.Write($"Array[{i}] = ");
        array[i] = int.Parse(Console.ReadLine()!);
    }

    return array;
}

void PrintArray(string text, int[] array)
{
    Console.Write(text);

    for (int i = 0; i < array.Length; i++)
        Console.Write(array[i] + " ");

    Console.WriteLine();
}

void PrintMatrix(string text, int[,] array)
{
    Console.WriteLine(text);

    for (int i = 0; i < array.GetLength(0); i++)
    {
        for (int j = 0; j < array.GetLength(1); j++)
            Console.Write($"{array[i, j],8}");

        Console.WriteLine();
    }
}

void PrintDoubleMatrix(string text, double[,] array)
{
    Console.WriteLine(text);

    for (int i = 0; i < array.GetLength(0); i++)
    {
        for (int j = 0; j < array.GetLength(1); j++)
            Console.Write($"{array[i, j],8:F2}");

        Console.WriteLine();
    }
}
