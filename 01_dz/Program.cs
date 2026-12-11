using System.Text;


//Console.WriteLine("It's easy\nto win forgiveness for being wrong; being right is what gets you\ninto real trouble\nBjarne Stroustrup");
string number = "";
//Console.WriteLine("Enter 1 number : ");
//number = Console.ReadLine();
//int n1= int.Parse(number);
//Console.WriteLine("Enter 2 number : ");
//number = Console.ReadLine();
//int n2= int.Parse(number);
//Console.WriteLine("Enter 3 number : ");
//number = Console.ReadLine();
//int n3= int.Parse(number);
//Console.WriteLine("Enter 4 number : ");
//number = Console.ReadLine();
//int n4= int.Parse(number);
//Console.WriteLine("Enter 5 number : ");
//number = Console.ReadLine();
//int n5= int.Parse(number);
//Console.WriteLine($"Sum : {n1+n2+n3+n4+n5}");
//int max;
//if (n1 > n2 && n1 > n3 && n1 > n4 && n1 > n5)
//{
//    max = n1;
//}
//else if (n2 > n1 && n2 > n3 && n2 > n4 && n2 > n5)
//{
//    max = n2;
//}
//else if (n3 > n1 && n3 > n2 && n3 > n4 && n3 > n5)
//{
//    max = n3;
//}
//else if (n4 > n1 && n4 > n2 && n4 > n3 && n4 > n5)
//{
//    max = n4;
//}
//else
//{
//    max = n5;
//}

//Console.WriteLine($"Max : {max}");
//int min;
//if (n1 < n2 && n1 < n3 && n1 < n4 && n1 < n5)
//{
//    min = n1;
//}
//else if (n2 < n1 && n2 < n3 && n2 < n4 && n2 < n5)
//{
//    min = n2;
//}
//else if (n3 < n1 && n3 < n2 && n3 < n4 && n3 < n5)
//{
//    min = n3;
//}
//else if (n4 < n1 && n4 < n2 && n4 < n3 && n4 < n5)
//{
//    min = n4;
//}
//else
//{
//    min = n5;
//}

//Console.WriteLine($"Min : {min}");
//Console.WriteLine($"Dobutok : {n1*n2*n3*n4*n5}");

//Console.WriteLine("Enter number : ");
//number = Console.ReadLine();
//string number2="";
//for (int i = number.Length - 1; i >= 0; i--)
//{
//    number2 = number2 + number[i];
//}
//Console.WriteLine(number2);

//string d1;
//Console.WriteLine("Enter the first number in diaposone : ");
//d1 = Console.ReadLine();
//int diaposone1 = int.Parse(d1);
//string d2;
//Console.WriteLine("Enter the second number in diaposone : ");
//d2 = Console.ReadLine();
//int diaposone2 = int.Parse(d2);
//int prev = 1 ;
//for (int i = 0; i <= diaposone2;)
//{
//    if (i >= diaposone1)
//    {
//        Console.WriteLine(i);
//    }

//    int next = prev + i;
//    prev = i;
//    i = next;


//}
//string n1;
//Console.WriteLine("Enter the first number : ");
//n1 = Console.ReadLine();
//int num1 = int.Parse(n1);
//string n2;
//Console.WriteLine("Enter the second number : ");
//n2 = Console.ReadLine();
//int num2 = int.Parse(n2);

//for (int i = num1; i <= num2; i++)
//{
//    Console.WriteLine();
//    for (int j = 1; j <= i; j++)
//    {
//        Console.Write(i);
//    }
//}
string hw;
string ch;
string symbol;
int lenght;
Console.WriteLine("Enter horizontal or wertical (h | w) : ");
hw = Console.ReadLine();
Console.WriteLine("Enter lenght of the line : ");
ch = Console.ReadLine();
lenght = int.Parse(ch);
Console.WriteLine("Enter symbol : ");
symbol = Console.ReadLine();
for (int i = 0; i < lenght; i++)
{
    if (hw == "h")
    {
        Console.Write(symbol);
    }
    else if (hw == "w")
    {
        Console.WriteLine(symbol);
    }
}