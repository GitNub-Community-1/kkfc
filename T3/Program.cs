List<int> bird = new List<int>() { 0, 2, 5, 3, 7, 8, 4 };
int BirdsCountToday()
{
    int cnt = 0;
    int pnt = 0;
    pnt = bird.Count();
    cnt = bird[pnt-1];
    return cnt;
}
System.Console.WriteLine($"Birds Count today is: {BirdsCountToday()}");