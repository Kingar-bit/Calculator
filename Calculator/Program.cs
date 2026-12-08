using System.Data;
bool running = true;
string arithmetic = "0";
DataTable Calculator = new
DataTable();

while (running)
{
    Console.WriteLine("Input ");
    arithmetic = Console.ReadLine() ?? "";
    if (arithmetic == "exit")
    {
        break;
    }
    else if (arithmetic == "help")
    {
        Console.WriteLine("usage");
        Console.WriteLine("only simple equations");
        Console.WriteLine("commands");
        Console.WriteLine("exit: exits the program");
        Console.WriteLine("help: repeats the instruction");
    }
    else
    {
        object result = Calculator.Compute(arithmetic, null);
        Console.WriteLine("your expression is " + arithmetic);
        Console.WriteLine();
        Console.WriteLine("your result is " + result);
        Console.WriteLine();
    }
}