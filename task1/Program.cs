

int a = 11;
var b = 0;

try
{
    System.Console.WriteLine($"Misol: {a/b}");
}
catch (Exception ex)
{
    System.Console.WriteLine(ex.Message);
}

