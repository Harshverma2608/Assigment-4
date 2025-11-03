using System;

delegate string FormatText(string input);

class TextFormatter
{
    public string ToUpperCase(string s) => s.ToUpper();
    public string ToLowerCase(string s) => s.ToLower();
}

/*class Program
{
    static void Main()
    {
        TextFormatter tf = new TextFormatter();

        FormatText ft1 = tf.ToUpperCase;
        FormatText ft2 = tf.ToLowerCase;

        string text = "Hello World";

        Console.WriteLine($"Original: {text}");
        Console.WriteLine($"Uppercase: {ft1(text)}");
        Console.WriteLine($"Lowercase: {ft2(text)}");
    }
}*/
