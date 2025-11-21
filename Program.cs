using System.Diagnostics;

const int totalElements = 200_000;

Stopwatch stopwatch = Stopwatch.StartNew();

List<int> list = [];

for (int i = 0; i < totalElements; i++)
    list.Insert(0, i);

while (list.Count > 0)
    list.RemoveAt(0);

stopwatch.Stop();
Console.WriteLine($"List (Insert/RemoveAt(0)): {stopwatch.ElapsedMilliseconds} ms.");

stopwatch.Restart();

Queue<int> queue = new();

for (int i = 0; i < totalElements; i++)
    queue.Enqueue(i);

while (queue.Count > 0)
    queue.Dequeue();

stopwatch.Stop();
Console.WriteLine($"Queue (Enqueue/Dequeue): {stopwatch.ElapsedMilliseconds} ms.");

stopwatch.Restart();

Stack<int> stack = new();

for (int i = 0; i < totalElements; i++)
    stack.Push(i);

while (stack.Count > 0)
    stack.Pop();

stopwatch.Stop();
Console.WriteLine($"Stack (Push/Pop): {stopwatch.ElapsedMilliseconds} ms.");