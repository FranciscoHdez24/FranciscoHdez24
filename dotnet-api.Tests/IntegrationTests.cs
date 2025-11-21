using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using dotnet_api.Models;

public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public IntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetUsers_InitiallyEmpty()
    {
        var client = _factory.CreateClient();
        var res = await client.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var users = await res.Content.ReadFromJsonAsync<User[]>();
        Assert.NotNull(users);
        Assert.Empty(users!);
    }

    [Fact]
    public async Task PostGetPutDelete_UserLifecycle()
    {
        var client = _factory.CreateClient();

        // Create
        var newUser = new User { Name = "Test", Email = "t@example.com" };
        var post = await client.PostAsJsonAsync("/api/users", newUser);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(created);
        Assert.Equal(1, created!.Id);

        // Get
        var get = await client.GetAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var got = await get.Content.ReadFromJsonAsync<User>();
        Assert.Equal("Test", got!.Name);

        // Update
        var update = new User { Name = "Updated", Email = "u@example.com" };
        var put = await client.PutAsJsonAsync($"/api/users/{created.Id}", update);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<User>();
        Assert.Equal("Updated", updated!.Name);

        // Delete
        var del = await client.DeleteAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, del.StatusCode);

        // Not found after delete
        var get2 = await client.GetAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, get2.StatusCode);
    }
}
