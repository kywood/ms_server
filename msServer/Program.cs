
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using msServer.Service;
using msServer.Service.Interfaces;



namespace MyApi
{
    public class Program
    {
        public static void Main(String[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1) Controller 라우팅 활성화
            builder.Services.AddControllers();

            builder.Services.AddScoped<IUserService, UserService>();

            // (선택) Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // (선택) 개발일 때 Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // 인증/인가 쓸 거면
            // app.UseAuthentication();
            app.UseAuthorization();

            // 2) 컨트롤러 매핑
            app.MapControllers();

            app.Run();
        }
    }

}