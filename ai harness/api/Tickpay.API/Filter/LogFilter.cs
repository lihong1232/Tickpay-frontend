using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

namespace templateAPI.Filter
{
    public class LogFilter : Attribute, IActionFilter
    {
        private const int MaxTextLength = 4000;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 只记录写操作，查询接口不记录
            if (!HttpMethods.IsPost(context.HttpContext.Request.Method))
            {
                return;
            }

            try
            {
                SystemLogEntity log = BuildLog(context);
                ISystemLogRepositoryInterface? repository =
                    context.HttpContext.RequestServices.GetService<ISystemLogRepositoryInterface>();
                if (repository != null)
                {
                    // 不等待写库结果，失败只记录到文件日志，不影响接口
                    Task.Run(() => SaveLog(repository, log));
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "记录业务日志失败");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        private SystemLogEntity BuildLog(ActionExecutingContext context)
        {
            string path = context.HttpContext.Request.Path.Value ?? "";
            string arguments = Newtonsoft.Json.JsonConvert.SerializeObject(context.ActionArguments);
            string text = path + " " + LogMasker.MaskJson(arguments);
            if (text.Length > MaxTextLength)
            {
                text = text.Substring(0, MaxTextLength);
            }

            SystemLogEntity log = new SystemLogEntity();
            log.TracingId = GetTracingId(context);
            log.UserIdentity = GetOwnerId(context);
            log.ModuleId = GetModuleId(context);
            log.Text = text;
            log.Type = (int)LogType.Information;
            log.CreateAt = DateTime.Now;
            return log;
        }

        private string GetTracingId(ActionExecutingContext context)
        {
            string traceId = context.HttpContext.Request.Headers["traceid"].ToString();
            if (string.IsNullOrEmpty(traceId))
            {
                return Guid.NewGuid().ToString();
            }
            return traceId;
        }

        private string? GetOwnerId(ActionExecutingContext context)
        {
            object? ownerId;
            if (context.ActionArguments.TryGetValue("ownerId", out ownerId) && ownerId != null)
            {
                string value = ownerId.ToString() ?? "";
                return value.Length > 100 ? value.Substring(0, 100) : value;
            }
            return null;
        }

        private int GetModuleId(ActionExecutingContext context)
        {
            object? controllerName;
            Module module;
            if (context.RouteData.Values.TryGetValue("controller", out controllerName)
                && Enum.TryParse<Module>(controllerName?.ToString(), out module))
            {
                return (int)module;
            }
            return 0;
        }

        private async Task SaveLog(ISystemLogRepositoryInterface repository, SystemLogEntity log)
        {
            try
            {
                await repository.Insert(log);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "写入 system_log 失败");
            }
        }
    }
}
