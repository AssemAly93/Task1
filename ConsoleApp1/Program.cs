// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

#region Book Region
//1
Book book = new Book();
book.Pages = 250;
book.Title = "C# Basic";
Console.WriteLine($"Book Title is: {book.Title}, and pages= {book.Pages}");

//2
Console.WriteLine(book.ToString());
Console.WriteLine(book.Equals(book));
Console.WriteLine(book.GetHashCode());
Console.WriteLine(book.GetType());
#endregion

#region ProblemSolveing
//3
// int pages = "464"; => Compile time error cause cant store string on integer 
int pages = 464; // => this is correct one

//4
try
{
	int number = 10;
	int zeroNumber = 0;
	var dividedByZero = number / zeroNumber;

}
catch (Exception)
{
    Console.WriteLine("Cannot divide by zero");
}
finally
{
	Console.WriteLine("Done");
}
#endregion

#region Casting
//5
pages = 300;
double pagesDouble = pages;
Console.WriteLine($"Double pages = {pagesDouble}");

//6
double price = 49.99;
int priceInt = (int)price;
Console.WriteLine($"Price Double = {price}, Price Integer = {priceInt}");

//7
string pagesText = "464";
pages = Convert.ToInt32(pagesText);
Console.WriteLine($"Pages as string = {pagesText}, Pages after Convert = {pages}");

//8
string yearText = "2023";
string badText = "abc";
try
{
	int yearNumber = int.Parse(yearText);
    Console.WriteLine($"Year after parse = {yearNumber}");
	int badNumber = int.Parse(badText);
    Console.WriteLine($"bad text after parse = {badNumber}");

}
catch (Exception)
{
	Console.WriteLine("Invalid number");
}

//9
pages = 464;
string pagesString = pages.ToString();
Console.WriteLine($"Pages string = {pagesString}, Type = {pagesString.GetType()}");

#endregion