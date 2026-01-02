



Console.Write("Vividitu datu:  (YYYY-MM-DD): ");
string klent = Console.ReadLine();

System.Console.WriteLine();

try
{
    DateTime klentDate = DateTime.ParseExact(klent, "yyyy-MM-dd", null);

    DateTime today = DateTime.Today;
    TimeSpan difference = today - klentDate;

    Console.WriteLine($"Proshlie dni: {difference.Days} .");
    System.Console.WriteLine("Do etogo chisla");
    System.Console.WriteLine();


}


catch (Exception)
{
    Console.WriteLine("Oshibka data nepravilen !!!");
}


