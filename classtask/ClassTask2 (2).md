
## 🔢 SECTION 1 — INT & STRING (10 задач)

---

## Task 1

Find the **maximum number** in a list.
Найдите **максимальное число** в списке.
Максимумро дар рӯйхат ёбед.

```csharp
List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
int max;
Console.WriteLine("Max number: " + max);
```

---

## Task 2

Find the **minimum number** in a list.
Найдите **минимальное число**.
Минимумро ёбед.

```csharp
List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
int min;
Console.WriteLine("Min number: " + min);
```

---

## Task 3

Count how many numbers are **greater than 5**.
Посчитайте сколько чисел больше 5.
Ҳисоб кунед чанд адад > 5.

```csharp
List<int> numbers = new List<int>{ 1, 6, 8, 3, 10 };
int count;
Console.WriteLine("Count: " + count);
```

---

## Task 4

Reverse the list.
Переверните список.
Рӯйхатро баръакс кунед.

```csharp
List<int> numbers = new List<int>{ 1, 2, 3, 4 };
Console.WriteLine("Reversed:");
```

---

## Task 5

Remove all numbers less than 3.
Удалите все числа меньше 3.
Ҳама ададҳои <3-ро нест кунед.

```csharp
List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
```

---

## Task 6

Convert all strings to **UPPERCASE**.
Переведите строки в верхний регистр.
Ҳама сатрҳоро ба ҳарфҳои калон табдил диҳед.

```csharp
List<string> words = new List<string>{ "hello", "world" };
```

---

## Task 7

Find the **longest word**.
Найдите самое длинное слово.
Калимаи дарозтаринро ёбед.

```csharp
List<string> words = new List<string>{ "hi", "programming", "code" };
string longest;
Console.WriteLine(longest);
```

---

## Task 8

Count words that start with letter **"a"**.
Посчитайте слова на "a".
Калимаҳое, ки бо "a" сар мешаванд.

```csharp
List<string> words = new List<string>{ "apple", "banana", "avocado" };
int count;
```

---

## Task 9

Sort strings alphabetically.
Отсортируйте строки.
Сатрҳоро сорт кунед.

```csharp
List<string> words = new List<string>{ "zebra", "apple", "cat" };
```

---

## Task 10

Check if list contains a specific word.
Проверьте содержит ли список слово.
Бубинед рӯйхат калимаро дорад ё не.

```csharp
List<string> words = new List<string>{ "hello", "world" };
bool exists;
Console.WriteLine(exists);
```

---

# 📦 SECTION 2 — OBJECTS (5 задач)

---

## Task 11

Create class `Student` and list of students. Print all names.
Создайте класс Student и выведите имена.
Класс Student созед ва номҳоро бароред.

```csharp
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}

List<Student> students = new List<Student>();
```

---

## Task 12

Find students older than 18.
Найдите студентов старше 18.
Студентҳои >18 ёбед.

```csharp
var result = students;
```

---

## Task 13

Find student with maximum age.
Найдите самого старшего студента.
Студенти калонтаринро ёбед.

```csharp
Student oldest;
```

---

## Task 14

Increase age of all students by 1.
Увеличьте возраст всех на 1.
Синну солро +1 кунед.

```csharp
```

---

## Task 15

Remove students younger than 16.
Удалите студентов младше 16.
Студентҳои <16-ро нест кунед.

```csharp
```

---

# 📅 SECTION 3 — DATETIME (5 задач)

---

## Task 16

Print only dates **after today**.
Выведите даты после сегодня.
Санаҳои баъд аз имрӯз.

```csharp
List<DateTime> dates = new List<DateTime>();
```

---

## Task 17

Find the **oldest date**.
Найдите самую старую дату.
Қадимтарин санаро ёбед.

```csharp
DateTime oldest;
```

---

## Task 18

Sort dates descending.
Отсортируйте по убыванию.
Ба тартиби камшавӣ сорт кунед.

```csharp
```

---

## Task 19

Count dates within last 7 days.
Посчитайте даты за последние 7 дней.
Санаҳои 7 рӯзи охирро ҳисоб кунед.

```csharp
int count;
```

---

## Task 20

Convert all dates to string format `"yyyy-MM-dd"`.
Преобразуйте даты в строку.
Санаро ба string табдил диҳед.

```csharp
List<string> result;
```