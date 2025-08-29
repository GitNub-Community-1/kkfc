List<int> bird = new List<int>() { 0, 2, 5, 3, 7, 8, 4 };
int cnt = 0;
int BirdCountLastWeek()
{
    foreach (var item in bird)
    {
        cnt += item;
    }
    return cnt;
}
System.Console.WriteLine($"Birds in the last week is a: {BirdCountLastWeek()}");