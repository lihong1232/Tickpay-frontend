using Microsoft.Extensions.Configuration;
using templateWorker;
using Utility;

// 配置必须先于任何数据库访问加载
Appsettings.Configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

Console.WriteLine("Worker 启动");
JobCollect jobCollect = new JobCollect();
await jobCollect.Start();
Console.ReadLine();