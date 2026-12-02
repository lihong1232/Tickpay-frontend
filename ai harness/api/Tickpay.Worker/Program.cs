// See https://aka.ms/new-console-template for more information
using templateWorker;

Console.WriteLine("Hello, World!");
JobCollect jobCollect = new JobCollect();
await jobCollect.Start();
Console.ReadLine();