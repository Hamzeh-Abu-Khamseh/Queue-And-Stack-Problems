using System;
using System.Reflection.Metadata.Ecma335;




public class Program
{
    

    public static void Main(string[] args)
    {
        Stack<string> pages = new Stack<string>();
        pages.Push("HomePage");
        pages.Push("SettingsPage");
        pages.Push("ProfilePage");
        
        Console.WriteLine("back from: " + pages.Pop()); // Output: ProfilePage
        Console.WriteLine("Navigating back to: " + pages.Peek()); // Output: ProfilePage
    }
}