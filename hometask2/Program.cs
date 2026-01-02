

int cnt = 0;

while (true)
{

    string input = Console.ReadLine()!;
    if(input != "End") cnt++;
    if(input == "End") break;

}

Console.WriteLine(cnt);