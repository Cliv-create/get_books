using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace get_books
{
    public class Book
    {
        public string Title { get; set; }
        public string Category { get; set; }
    }

    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _validToken = "123";

        public TokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only check for /getbooks endpoint
            if (context.Request.Path.StartsWithSegments("/getbooks"))
            {
                var token = context.Request.Query["token"].ToString();
                if (token != _validToken)
                {
                    context.Response.ContentType = "text/html; charset=utf-8";
                    await context.Response.WriteAsync("<h3>Не авторизован. Неверный токен.</h3><a href='/login'>Перейти к авторизации</a>");
                    return;
                }
            }

            await _next(context);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.UseMiddleware<TokenMiddleware>();

            var books = new List<Book>
            {
                new Book { Title = "ASP.NET Core Basics", Category = "programming" },
                new Book { Title = "C# in Depth", Category = "programming" },
                new Book { Title = "Classical Music 101", Category = "music" },
                new Book { Title = "Jazz Improvisation", Category = "music" },
                new Book { Title = "Fantasy Novel", Category = "fiction" }
            };

            app.MapGet("/allbooks", async context =>
            {
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync(@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                        <title>Все книги</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
                    </head>
                    <body class='container py-4'>
                        <h2>Все книги</h2>
                        <table class='table table-striped table-bordered'>
                            <thead>
                                <tr><th>Название</th><th>Категория</th></tr>
                            </thead>
                            <tbody>");
                                    foreach (var b in books)
                                        await context.Response.WriteAsync($"<tr><td>{b.Title}</td><td>{b.Category}</td></tr>");
                                    await context.Response.WriteAsync(@"
                            </tbody>
                        </table>
                        <a href='/' class='btn btn-secondary mt-3'>Назад</a>
                    </body>
                    </html>"
                );
            });

            app.MapGet("/getbooks", async context =>
            {
                var category = context.Request.Query["category"].ToString();

                var filtered = string.IsNullOrWhiteSpace(category)
                    ? books
                    : books.Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync($@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                        <title>Книги в {category}</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
                    </head>
                    <body class='container py-4'>
                        <h2>Книги в категории: {category}</h2>
                        <table class='table table-striped table-bordered'>
                            <thead>
                                <tr><th>Название</th><th>Категория</th></tr>
                            </thead>
                            <tbody>");
                                    foreach (var b in filtered)
                                        await context.Response.WriteAsync($"<tr><td>{b.Title}</td><td>{b.Category}</td></tr>");
                                    await context.Response.WriteAsync(@"
                            </tbody>
                        </table>
                        <a href='/' class='btn btn-secondary mt-3'>Назад</a>
                    </body>
                    </html>"
                );
            });

            app.MapGet("/login", async context =>
            {
                context.Response.ContentType = "text/html; charset=utf-8";

                await context.Response.WriteAsync(@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                        <title>Login</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
                    </head>
                    <body class='container py-4'>
                        <h2>Введите токен</h2>
                        <form method='get' action='/getbooks'>
                            <div class='input-group mb-3'>
                                <input type='text' class='form-control' name='token' placeholder='Введите токен...'>
                                <input type='text' class='form-control' name='category' placeholder='Введите категорию (опционально)'>
                                <button class='btn btn-primary' type='submit'>Получить книги</button>
                            </div>
                        </form>
                        <a href='/'>Назад</a>
                    </body>
                    </html>"
                );
            });

            app.MapGet("/", async context =>
            {
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync(@"
                    <h2>Добро пожаловать</h2>
                    <ul>
                        <li><a href='/allbooks'>Все книги</a></li>
                        <li><a href='/login'>Авторизуйтесь, чтобы фильтровать книги</a></li>
                    </ul>"
                );
            });

            app.Run();
        }
    }
}
