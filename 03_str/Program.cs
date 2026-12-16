using System.Text;

Console.Write("Enter text : ");
string text1 = Console.ReadLine()!;

Console.Write("Enter text to insert : ");
string insertText = Console.ReadLine()!;

Console.Write("Enter position : ");
int position = int.Parse(Console.ReadLine()!);

string result1 = text1.Insert(position, insertText);
Console.WriteLine($"Result : {result1}");
Console.WriteLine();


Console.Write("Enter word or phrase : ");
string text2 = Console.ReadLine()!;
string palindromeText = text2.Replace(" ", "").ToLower();
bool isPalindrome = true;

for (int i = 0; i < palindromeText.Length / 2; i++)
{
    if (palindromeText[i] != palindromeText[palindromeText.Length - 1 - i])
    {
        isPalindrome = false;
        break;
    }
}

if (isPalindrome)
    Console.WriteLine("The text is a palindrome.");
else
    Console.WriteLine("The text is not a palindrome.");

Console.WriteLine();

Console.Write("Enter text : ");
string text3 = Console.ReadLine()!;

int lowerCount = 0;
int upperCount = 0;

for (int i = 0; i < text3.Length; i++)
{
    if (char.IsLower(text3[i]))
        lowerCount++;

    if (char.IsUpper(text3[i]))
        upperCount++;
}

double lowerPercent = 0;
double upperPercent = 0;

if (text3.Length > 0)
{
    lowerPercent = (double)lowerCount / text3.Length * 100;
    upperPercent = (double)upperCount / text3.Length * 100;
}

Console.WriteLine($"Lowercase letters : {lowerPercent:F2}%");
Console.WriteLine($"Uppercase letters : {upperPercent:F2}%");
Console.WriteLine();

Console.Write("Enter words separated by spaces : ");
string text4 = Console.ReadLine()!;
string[] words4 = text4.Split(new char[] { ' ' },
    StringSplitOptions.RemoveEmptyEntries);

Console.Write("Enter word length : ");
int wordLength4 = int.Parse(Console.ReadLine()!);

for (int i = 0; i < words4.Length; i++)
{
    if (words4[i].Length == wordLength4 && words4[i].Length >= 3)
        words4[i] = words4[i].Substring(0, words4[i].Length - 3) + "$";
}

Console.WriteLine($"Result : {string.Join(" ", words4)}");
Console.WriteLine();

Console.Write("Enter text : ");
string text5 = Console.ReadLine()!;
string[] words5 = text5.Split(new char[] { ' ', '.', ',', '!', '?' },
    StringSplitOptions.RemoveEmptyEntries);

Console.Write("Enter word number : ");
int wordNumber5 = int.Parse(Console.ReadLine()!);

if (wordNumber5 > 0 && wordNumber5 <= words5.Length)
    Console.WriteLine($"First letter : {words5[wordNumber5 - 1][0]}");
else
    Console.WriteLine("There is no word with this number.");

Console.WriteLine();

Console.Write("Enter words with spaces : ");
string text6 = Console.ReadLine()!;
string[] words6 = text6.Split(new char[] { ' ' },
    StringSplitOptions.RemoveEmptyEntries);

string result6 = string.Join("*", words6);
Console.WriteLine($"Result : {result6}");
Console.WriteLine();

StringBuilder builder = new StringBuilder();
string word7;

Console.WriteLine("Enter words. The last word must end with a dot.");

do
{
    word7 = Console.ReadLine()!;

    if (builder.Length > 0)
        builder.Append(", ");

    builder.Append(word7);
}
while (!word7.EndsWith("."));
 
Console.WriteLine($"Result : {builder}");
