Console.WriteLine("My solution to reverse text using Array");
string pangram = "The quick brown fox jumps over the lazy dog";
Console.WriteLine($"Initial text: { pangram}");
char[] wordsArray = pangram.ToCharArray();
Array.Reverse(wordsArray);
string result = new string(wordsArray);
string[] items = result.Split(' ');
Array.Reverse(items);
Console.Write("Reverse text:");
foreach (string word in items)
{
    Console.Write($" {word}");

}

