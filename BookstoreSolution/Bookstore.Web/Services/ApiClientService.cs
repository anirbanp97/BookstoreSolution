using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Bookstore.Models.DTOs;

namespace Bookstore.Web.Services
{
    public class ApiClientService : IApiClientService
    {
        private readonly HttpClient _http;
        public ApiClientService(HttpClient http) => _http = http;

        public async Task<IEnumerable<BookDto>> GetBooksAsync(int page = 1, int pageSize = 20, string? q = null)
        {
            var url = $"/api/books?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(q)) url += $"&q={Uri.EscapeDataString(q)}";
            var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<IEnumerable<BookDto>>();
            return data ?? Array.Empty<BookDto>();
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var resp = await _http.GetAsync($"/api/books/{id}");
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<BookDto>();
        }
    }

    // small DTO to represent API's login response (matches Bookstore.API.AuthController's OK payload)
    public class UserInfo
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }

    // Request DTOs for auth calls (API expects fields: Email, PasswordHash (plain password here), Username, Role)
    public class RegisterRequest
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Customer";
    }

    public class LoginRequest
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    //public interface IApiClientService
    //{
    //    Task<IEnumerable<BookDto>> GetBooksAsync(int page = 1, int pageSize = 20, string? q = null);
    //    Task<BookDto?> GetBookByIdAsync(int id);

    //    // Auth-specific
    //    Task<int?> RegisterAsync(RegisterRequest request);
    //    Task<UserInfo?> LoginAsync(LoginRequest request);
    //}

    //public class ApiClientService : IApiClientService
    //{
    //    private readonly HttpClient _http;
    //    public ApiClientService(HttpClient http) => _http = http;

    //    public async Task<IEnumerable<BookDto>> GetBooksAsync(int page = 1, int pageSize = 20, string? q = null)
    //    {
    //        var url = $"/api/books?page={page}&pageSize={pageSize}";
    //        if (!string.IsNullOrWhiteSpace(q)) url += $"&q={Uri.EscapeDataString(q)}";
    //        var resp = await _http.GetAsync(url);
    //        resp.EnsureSuccessStatusCode();
    //        return await resp.Content.ReadFromJsonAsync<IEnumerable<BookDto>>() ?? Array.Empty<BookDto>();
    //    }

    //    public async Task<BookDto?> GetBookByIdAsync(int id)
    //    {
    //        var resp = await _http.GetAsync($"/api/books/{id}");
    //        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
    //        resp.EnsureSuccessStatusCode();
    //        return await resp.Content.ReadFromJsonAsync<BookDto>();
    //    }

    //    // Auth: Register
    //    public async Task<int?> RegisterAsync(RegisterRequest request)
    //    {
    //        // API's /api/auth/register expects a User model - we send fields matching that controller
    //        var payload = new
    //        {
    //            Username = request.Username,
    //            Email = request.Email,
    //            PasswordHash = request.Password, // API will hash server-side
    //            Role = request.Role
    //        };

    //        var resp = await _http.PostAsJsonAsync("/api/auth/register", payload);
    //        if (resp.IsSuccessStatusCode)
    //        {
    //            // API returns { UserId = newId } in response body
    //            var obj = await resp.Content.ReadFromJsonAsync<Dictionary<string, int>>();
    //            if (obj != null && obj.TryGetValue("UserId", out var id)) return id;
    //        }
    //        return null;
    //    }

    //    // Auth: Login -> returns basic user info (id, username, email, role)
    //    public async Task<UserInfo?> LoginAsync(LoginRequest request)
    //    {
    //        var payload = new
    //        {
    //            Email = request.Email,
    //            PasswordHash = request.Password // API expects plain password then hashes server-side
    //        };

    //        var resp = await _http.PostAsJsonAsync("/api/auth/login", payload);
    //        if (!resp.IsSuccessStatusCode) return null;

    //        var user = await resp.Content.ReadFromJsonAsync<UserInfo?>();
    //        return user;
    //    }
    //}
}
