List<int> bird = new List<int>() {2, 5, 0, 7, 4, 1};
int BirdsCountToday()
{
    int cnt = 0;
    int pnt = 0;
    pnt = bird.Count();
    cnt = bird[pnt - 1];
    return cnt;
}
int BirdCountIncreamentCountTodays()
{
    return BirdsCountToday() + 1;
}
System.Console.WriteLine($"Birds today + 1 is a: {BirdCountIncreamentCountTodays()}");