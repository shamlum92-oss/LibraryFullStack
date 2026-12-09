using System.Net.Http.Json;
using LibraryClient;

namespace LibraryClient.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;

    public BookApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Book>>("api/books") ?? [];
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Book>($"api/books/{id}");
    }

    public async Task<bool> CreateBookAsync(CreateBookRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/books", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/books/{id}");
        return response.IsSuccessStatusCode;
    }
}