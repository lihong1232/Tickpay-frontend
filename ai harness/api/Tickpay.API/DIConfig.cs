using Autofac;
using Autofac.Extensions.DependencyInjection;
using templateAPI.Controllers;
using templateAPI.Interceptor;
using Tickpay.Infrastructure.InfrastructureLayer;
using Tickpay.Services.User;

namespace templateAPI
{
    public class DIConfig
    {
        public static object locker = new object();
        public static void Register(WebApplicationBuilder builder)
        {
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
            {
                RegisterRepository(builder);
                RegisterService(builder);
                RegisterController(builder);
            });
        }

        private static void RegisterRepository(ContainerBuilder builder)
        {
            builder.RegisterType<UserRepository>().As<IUserRepositoryInterface>().SingleInstance();
            builder.RegisterType<SystemLogRepository>().As<ISystemLogRepositoryInterface>().SingleInstance();
            builder.RegisterType<ErrorLogRepository>().As<IErrorLogRepositoryInterface>().SingleInstance();
            builder.RegisterType<CustomerRepository>().As<ICustomerRepository>().SingleInstance();
            builder.RegisterType<RoleRepository>().As<IRoleRepository>().SingleInstance();
            builder.RegisterType<RolePermissionRepository>().As<IRolePermissionRepository>().SingleInstance();


        }
        private static void RegisterService(ContainerBuilder builder)
        {
            builder.RegisterType<UserService>().As<IUserService>()
                 .SingleInstance();
            builder.RegisterType<CustomerService>().As<ICustomerService>()
            .SingleInstance();

            builder.RegisterType<RoleService>().As<IRoleService>()
       .SingleInstance();

            builder.RegisterType<RolePermissionService>().As<IRolePermissionService>()
       .SingleInstance();
        }

        private static void RegisterController(ContainerBuilder builder)
        {
            builder.RegisterType<UserController>().SingleInstance();
            builder.RegisterType<LogInterceptor>();//拦截器不起作用 原因还没找到 暂时用filter代替
        }

        public static bool IsAjax(HttpContext context)
        {
            bool isAjaxCall = context.Request.Headers["x-requested-with"] == "XMLHttpRequest";
            return isAjaxCall;
        }
    }
}
