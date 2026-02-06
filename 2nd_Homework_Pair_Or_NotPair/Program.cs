// Instructions: Using the knowledge acquired, you must develop a program that asks the user for a number and
// the program indicates whether it is even or odd.

// Global variable
int number;

// Main program
Console.WriteLine("ParityExpress — Enter a number and I'll tell you if it's even or odd.");
Console.Write("Please enter a number: ");

while (!int.TryParse(Console.ReadLine(), out number)) // Input validation
{
    Console.Clear();
    Console.Write("Invalid input. Please enter a number: ");
}

// Check if the number is even or odd
if (number % 2 == 0)
{
    Console.WriteLine($"The number {number} is even.");
}
else
{
    Console.WriteLine($"The number {number} is odd.");
}