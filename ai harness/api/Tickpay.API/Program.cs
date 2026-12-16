
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.PeriodicBatching;
using System.Net;
using templateAPI;
using Tickpay.API.Logging;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) =>
{
    loggerConfig.ReadFrom.Configuration(context.Configuration);

    if (context.Configuration.GetValue<bool>("ErrorLogToDb:Enabled"))
    {
        PeriodicBatchingSinkOptions options = new PeriodicBatchingSinkOptions();
        options.BatchSizeLimit = 50;
        options.Period = TimeSpan.FromSeconds(5);
        PeriodicBatchingSink dbSink = new PeriodicBatchingSink(new ErrorLogSink(new ErrorLogRepository()), options);
        loggerConfig.WriteTo.Sink(dbSink, LogEventLevel.Error);
    }
});

Appsettings.Configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

var str = Appsettings.Configuration.GetSection("db:MysqlConnectionString").Value;
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(d =>
{
    d.SwaggerDoc("v1", new OpenApiInfo() { Title = "api Swagger", Version = "1.0", Description = "第一版Description" });
    var dic = AppContext.BaseDirectory;
    //d.IncludeXmlComments(dic + "/TickpayAPI.xml", true);
    d.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Description = "请输入token,格式为Bearer xxx,请注意中间有空格",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    d.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
        new OpenApiSecurityScheme{
             Reference=new OpenApiReference{
                 Id="Bearer",
                 Type=ReferenceType.SecurityScheme
             }
        },new string[]{ }
        }
    });
});

DIConfig.Register(builder);

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEnd", policy =>
    {
        string[] origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new string[0];
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// 放在最前面，保证异常响应也带跨域头
app.UseCors("FrontEnd");

//全局的异常过滤 在这有一个统一的返回值
app.UseExceptionHandler(options =>
{
    options.Run(async context =>
    {
        string traceId = context.Request.Headers["traceid"];
        string url = context.Request.Path;
        string method = context.Request.Method;
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";
        var exceptionObject = context.Features.Get<IExceptionHandlerFeature>();
        if (null != exceptionObject)
        {
            var infomation = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                Method = method,
                Url = url,
                TraceId = traceId,
                ErrorMessage = exceptionObject.Error.ToString(),
                exceptionObject.Error.StackTrace
            });
            Log.Error(exceptionObject.Error, "未处理异常 {Method} {Url} TraceId={TraceId}", method, url, traceId);
       
            var showMessage = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                ErrorMessage = "Something is wrong , please contact the admin.",
                Detail = exceptionObject.Error.ToString()
            });
            if (DIConfig.IsAjax(context))//ajax请求
            {
                await context.Response.WriteAsync(showMessage).ConfigureAwait(false);
            }
            else//普通页面请求
            {
                await context.Response.WriteAsync(showMessage).ConfigureAwait(false);
            }
        }
    });
});
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

