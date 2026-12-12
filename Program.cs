
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Content("""
        <!DOCTYPE html>
        <html lang="es">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>Hola Mundo - C#</title>
            <style>
                body {
                    font-family: Arial, sans-serif;
                    background: #f0f2f5;
                    display: flex;
                    justify-content: center;
                    align-items: center;
                    min-height: 100vh;
                    margin: 0;
                }

                .container {
                    background: white;
                    padding: 50px;
                    border-radius: 15px;
                    text-align: center;
                    box-shadow: 0 4px 15px #0002;
                }

                h1 {
                    color: #512bd4;
                }

                p {
                    color: #555;
                }
            </style>
        </head>
        <body>
            <div class="container">
                <h1>¡Hola, mundo!</h1>
                <p>Mi primera aplicación web con C# y ASP.NET Core.</p>
                <p>Ejecutándose con Docker.</p>
            </div>
        </body>
        </html>
        """, "text/html");
});

app.Run();
