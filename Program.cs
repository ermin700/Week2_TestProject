
string[] fruits = { "Apple", "Peach", "Cherry", "Plum" ,"Banana", "Mango" };
Console.WriteLine("Unsorted...");
string[] displayedFruits = new string[fruits.Length];
Array.Copy(fruits, displayedFruits, fruits.Length);
foreach (var fruit in displayedFruits)
{
    Console.WriteLine($"-- {fruit}");
}

Console.WriteLine("Sorted...");
Array.Sort(displayedFruits);
foreach (var fruit in displayedFruits)
{
    Console.WriteLine($"-- {fruit}");
}