// 1
List<string> list = new List<string>();

// 2
list.Add("apple");
list.Add("banana");
list.Add("orange");

// 3
Console.WriteLine("Count: " + list.Count);

// 4
Console.WriteLine("Elements:");
foreach (var item in list)
{
    Console.WriteLine(item);
}

// 5
list.Remove("banana");

// 6
Console.WriteLine("Contains apple: " + list.Contains("apple"));

// 7
List<string> newList = new List<string>(list);

// 8
list.Clear();

// 9
list.Insert(0, "grape");

// 10
if (list.Count > 2)
{
    string removed = list[2];
    list.RemoveAt(2);
    Console.WriteLine("Removed: " + removed);
}

// 11
Console.WriteLine("Is empty: " + (list.Count == 0));

list.Add("apple");
list.Add("orange");
list.Add("banana");

// 12
list.Sort();

// 13
list.Reverse();

// 14
List<string> anotherList = new List<string> { "kiwi", "melon" };
list.AddRange(anotherList);

// 15
Console.WriteLine("Index of apple: " + list.IndexOf("apple"));

// 16
list.RemoveAll(x => x.Length > 5);

// 17
int countA = list.Count(x => x.StartsWith("a"));
Console.WriteLine("Starts with 'a': " + countA);

// 18
list.Sort();
list.Reverse();

// 19
string result = string.Join(", ", list);
Console.WriteLine("Final string: " + result);
