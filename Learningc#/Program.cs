// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;

string[] names = { "Alice", "Bob", "Charlie" };

var filtered = names
    .Where(n => n.Length > 3)
    .OrderBy(n => n);

foreach (var name in filtered)
{
    Console.WriteLine(name);
}
