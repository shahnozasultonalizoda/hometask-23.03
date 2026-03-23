//task1

// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// int max = numbers.Max();
// Console.WriteLine("Max number: " + max);

//task2

// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// int min = numbers.Min();
// Console.WriteLine("Min number: " + min);

//task3

// List<int> numbers = new List<int>{ 1, 6, 8, 3, 10 };
// int count = numbers.Count(m => m>5);
// Console.WriteLine("Count: " + count);

//task4
// List<int> numbers = new List<int>{ 1, 2, 3, 4 };
// numbers.Reverse();

// Console.Write("Reversed : ");

// foreach (var item in numbers)
// {
//     System.Console.Write(item + " ");
// }

//task5

// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// numbers.RemoveAll(p => p < 3 );
// foreach (var item in numbers)
// {
//     System.Console.Write(item + " ");
// }

//task6
// List<string> words = new List<string>{ "hello", "world" };
// foreach (var item in words)
// {
//     System.Console.Write(item.ToUpper() + " ");
// }

//task7  ??
// List<string> words = new List<string>{ "hi", "programming", "code" };

// string longest;
// foreach (var item in words)
// {
//     if(item.Length() > longest)
//     longest = item.Length;
// }
// Console.WriteLine(longest);

//task8
// List<string> words = new List<string>{ "apple",  "banana", "avocado" };

// int count = words.Count(p => p[0] == 'a');
// System.Console.WriteLine(count);

//task8

// List<string> words = new List<string>{ "apple", "banana", "avocado" };

// int count = words.Count(p => p.StartsWith('a'));
// System.Console.WriteLine(count);

//task9

// using System.Collections;

// List<string> words = new List<string>{ "zebra", "apple", "cat" };
// words.Sort();
// foreach (var item in words)
// {
//     System.Console.Write(item + " ");
// }

//task10
// List<string> words = new List<string>{ "hello", "world" };
// bool exists= words.Contains("hell");
// Console.WriteLine(exists);


//task11
using classtask;

// List<Student> students = new List<Student>();

// var student = new Student()
// {
//     Id = 1,
//     Name = "Shahrom",
//     Age = 23

// };

// var student2 = new Student()
// {
//     Id = 2,
//     Name = "Shahnoza",
//     Age = 21
// };

// var student3 = new Student()
// {
//     Id = 3,
//     Name = "Surush",
//     Age = 19
// };

// students.Add(student);
// students.Add(student2);
// students.Add(student3);

// foreach (var item in students)
// {
//     System.Console.WriteLine(item.Name);
// }

//task11

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Shahrom", Age = 23 },
    new Student { Id = 2, Name = "Shahnoza", Age = 21 },
    new Student { Id = 3, Name = "Surush", Age = 19 }
};

foreach (var student in students)
{
    Console.WriteLine(student.Name);
}
System.Console.WriteLine();

//task12

foreach (var item in students)
{
    if(item.Age > 18)
    {
        System.Console.Write(item.Name + " ");
    }
}
System.Console.WriteLine();

//task13
Student oldest = students[0];
foreach (var item in students)
{
    if(item.Age > oldest.Age)
    item.Age = oldest.Age;
}
System.Console.WriteLine(oldest.Name);

//task15
students.RemoveAll(a => a.Age < 16);
foreach (var item in students)
{
    System.Console.WriteLine(item.Id+ ". " + item.Name);
}


//task14

foreach (var item in students)
{
    item.Age++;
    System.Console.WriteLine(item.Age + " ");
}

//task15
List<DateTime> dates = new List<DateTime>()
{
    new DateTime(2026 , 03 , 20),
    new DateTime(2026 , 05 , 10),
    new DateTime(2026 , 07 , 4)
};
DateTime oldest = dates.Min();

Console.WriteLine(oldest.ToShortDateString());