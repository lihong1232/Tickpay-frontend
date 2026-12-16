using Serilog.Debugging;
using Serilog.Events;
using Serilog.Sinks.PeriodicBatching;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.InfrastructureLayer;

namespace Tickpay.API.Logging
{
    // 批量把错误日志写入 error_log 表，写库失败只记录到 SelfLog，不影响接口
    public class ErrorLogSink : IBatchedLogEventSink
    {
        private readonly IErrorLogRepositoryInterface _repository;

        public ErrorLogSink(IErrorLogRepositoryInterface repository)
        {
            _repository = repository;
        }

        public async Task EmitBatchAsync(IEnumerable<LogEvent> batch)
        {
            foreach (LogEvent logEvent in batch)
            {
                try
                {
                    await _repository.Insert(ToEntity(logEvent));
                }
                catch (Exception ex)
                {
                    SelfLog.WriteLine("写入 error_log 失败: {0}", ex.Message);
                }
            }
        }

        public Task OnEmptyBatchAsync()
        {
            return Task.CompletedTask;
        }

        private ErrorLogEntity ToEntity(LogEvent logEvent)
        {
            ErrorLogEntity entity = new ErrorLogEntity();
            entity.CreateAt = logEvent.Timestamp.LocalDateTime;
            entity.Level = logEvent.Level.ToString();
            entity.Message = logEvent.RenderMessage();
            if (logEvent.Exception != null)
            {
                entity.Exception = logEvent.Exception.ToString();
            }
            entity.TracingId = GetProperty(logEvent, "TraceId", 100);
            entity.Url = GetProperty(logEvent, "Url", 500);
            entity.Method = GetProperty(logEvent, "Method", 20);
            return entity;
        }

        private string? GetProperty(LogEvent logEvent, string name, int maxLength)
        {
            LogEventPropertyValue? value;
            if (!logEvent.Properties.TryGetValue(name, out value))
            {
                return null;
            }
            ScalarValue? scalar = value as ScalarValue;
            if (scalar != null && scalar.Value == null)
            {
                return null;
            }
            string text = value.ToString().Trim('"');
            if (text.Length > maxLength)
            {
                text = text.Substring(0, maxLength);
            }
            return text;
        }
    }
}
