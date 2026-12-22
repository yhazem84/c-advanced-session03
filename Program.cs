using System.Collections.Generic;

#region Ex.1: Student Grade Manager
Console.WriteLine("--- Student Grade Manager ---");
List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

foreach (int grade in grades)
{
    Console.WriteLine($"Grade: {grade}");
}
Console.WriteLine("---------------------------");
Console.WriteLine($"Grades count: {grades.Count}");
Console.WriteLine($"First grade: {grades[0]}");
Console.WriteLine($"Last grade: {grades[grades.Count - 1]}");
Console.WriteLine("---------------------------");

grades.Sort();
Console.WriteLine("Grades after sorting:");
foreach (int grade in grades)
{
    Console.WriteLine($"Grade: {grade}");
}
Console.WriteLine("---------------------------");

int firstGradeAbove90 = grades.Find(grade => grade > 90);


var failingGrades = grades.FindAll(grade => grade < 75);


grades.RemoveRange(0,2);

Console.WriteLine($"Contains 100: {grades.Contains(100)}");
Console.WriteLine("---------------------------");

List<string> stringGrades = new List<string>();

for (int i = 0; i < grades.Count; i++)
{
    stringGrades.Add($"Grade: {grades[i]}");
}

foreach (string strGrade in stringGrades)
{
    Console.WriteLine(strGrade);
}
Console.WriteLine("---------------------------");
Console.WriteLine("---------------------------");
#endregion

#region Ex.2: Leaderboard
Console.WriteLine("--- Leaderboard ---");
SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

leaderboard.Add(500, "Ahmed");
leaderboard.Add(200, "Sara");
leaderboard.Add(800, "Ali");
leaderboard.Add(350, "Mona");

foreach (var entry in leaderboard)
{
    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
}
Console.WriteLine("---------------------------");

Console.WriteLine($"First key: {leaderboard.Keys.First()}, First value: {leaderboard[leaderboard.Keys.First()]}");
Console.WriteLine("---------------------------");

Console.WriteLine($"Key 500 Exists: {leaderboard.ContainsKey(500)}");
Console.WriteLine("---------------------------");

if (leaderboard.TryGetValue(999,out string value))
{
    Console.WriteLine($"Value for key 999: {value}");
}
else
{
    Console.WriteLine("Key 999 not found.");
}
Console.WriteLine("---------------------------");

if (leaderboard.TryGetValue(200, out var removedValue))
    leaderboard.Remove(200);
else
    Console.WriteLine("Key 200 not found.");

foreach (var entry in leaderboard)
{
    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
}
Console.WriteLine("---------------------------");
Console.WriteLine("---------------------------");
#endregion

#region Ex.3: Phone Book
Console.WriteLine("--- Phone Book ---");
Dictionary<string, string> phoneBook = new Dictionary<string, string>
{
    {"Ahmed","01222222"},
    {"Sara","01111111"},
    {"Ali","01000000"},
    {"Omar","01555555" }
};
phoneBook["Youssef"] = "01000000";

try
{
    phoneBook.Add("Ali", "012222222");
}
catch (ArgumentException)
{
    Console.WriteLine("Key = \"Ali\" can't be duplicated.");
}

Console.WriteLine("---------------------------");

if(phoneBook.TryAdd("Sara", "01111111"))
{
    Console.WriteLine("Key = \"Sara\" added successfully.");
}
else
{
    Console.WriteLine("Key = \"Sara\" already exists.");
}

Console.WriteLine("---------------------------");

if(phoneBook.ContainsKey("Muhammed"))
    Console.WriteLine($"Phone number of Muhammed: {phoneBook["Muhammed"]}");
else
    Console.WriteLine("Key = \"Muhammed\" not found.");

Console.WriteLine("---------------------------");

string searchedName = phoneBook.TryGetValue("Hazem", out string phoneNumber) ? phoneNumber : "Not found";
Console.WriteLine($"Phone number of Hazem: {searchedName}");

Console.WriteLine("---------------------------");

Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");

Console.WriteLine("---------------------------");
Console.WriteLine("---------------------------");
#endregion

#region Ex.4: Email Validator
Console.WriteLine("--- Email Validator ---");
HashSet<string> emailSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

emailSet.Add("ahmed@test.com");
emailSet.Add("AHMED@test.com");
emailSet.Add("sara@test.com");
emailSet.Add("Sara@Test.Com");

Console.WriteLine($"Emails Count: {emailSet.Count}"); // Emails are only 2 as the HashSet ignores case sensitivity and duplicates.

Console.WriteLine("---------------------------");

HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

//setA.UnionWith(setB);
//Console.WriteLine("Union:");
//foreach (var item in setA)
//{
//    Console.WriteLine(string.Join(", ", item));
//}
//Console.WriteLine("---------------------------");

//setA.IntersectWith(setB);
//Console.WriteLine("Intersection:");
//foreach (var item in setA)
//{
//    Console.WriteLine(string.Join(", ", item));
//}
//Console.WriteLine("---------------------------");

//setA.ExceptWith(setB);
//Console.WriteLine("Difference:");
//foreach (var item in setA)
//{
//    Console.WriteLine(string.Join(", ", item));
//}
//Console.WriteLine("---------------------------");

if(new HashSet<int> { 1,2}.IsSubsetOf(setA))

    Console.WriteLine("The set {1, 2} is a subset of setA.");
else
    Console.WriteLine("The set {1, 2} is not a subset of setA.");
Console.WriteLine("---------------------------");


//We haven't taken Queue and Stack yet


#endregion