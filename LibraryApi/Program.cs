var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowBlazorClient");

var books = new List<BookItem>
{
    new(1, "Clean Code", "Robert C. Martin", "9780132350884", 2008, true),
    new(2, "The Pragmatic Programmer", "Andrew Hunt, David Thomas", "9780135957059", 2019, true)
};
var nextId = 3;

app.MapGet("/api/books", () => Results.Ok(books));

app.MapGet("/api/books/{id:int}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);
    return book is not null ? Results.Ok(book) : Results.NotFound();
});

app.MapPost("/api/books", (CreateBookDto request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
    {
        return Results.BadRequest("Title and Author are required.");
    }

    var created = new BookItem(
        nextId++,
        request.Title.Trim(),
        request.Author.Trim(),
        request.Isbn?.Trim() ?? string.Empty,
        request.PublishedYear,
        request.IsAvailable
    );

    books.Add(created);
    return Results.Created($"/api/books/{created.Id}", created);
});

app.MapDelete("/api/books/{id:int}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);
    if (book is null)
    {
        return Results.NotFound();
    }

    books.Remove(book);
    return Results.NoContent();
});

app.Run();

record BookItem(int Id, string Title, string Author, string Isbn, int PublishedYear, bool IsAvailable);
record CreateBookDto(string Title, string Author, string? Isbn, int PublishedYear, bool IsAvailable = true);