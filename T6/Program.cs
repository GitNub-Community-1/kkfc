List<int> bird = new List<int>() { 2, 5, 0, 7, 4, 1 };
int cnt = 0;
int a = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < a; i++)
{
    cnt += bird[i];
}
System.Console.WriteLine($"Bird in this {a} days sum is {cnt}");