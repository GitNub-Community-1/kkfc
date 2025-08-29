List<int> bird = new List<int>() { 2, 5, 0, 7, 4, 1 };
bool cnt = bird.Any(e => e == 0);
System.Console.WriteLine($"Бывало ли такое что птиц не было вообще хоть день? {cnt}");