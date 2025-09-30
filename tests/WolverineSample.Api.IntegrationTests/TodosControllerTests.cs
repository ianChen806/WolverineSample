using System.Net;
using System.Net.Http.Json;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.IntegrationTests;

public class TodosControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsSuccessStatusCode()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/todos");

        // Assert
        response.EnsureSuccessStatusCode();
        var todos = await response.Content.ReadFromJsonAsync<List<TodoItem>>();
        Assert.NotNull(todos);
    }

    [Fact]
    public async Task Create_ReturnsCreatedTodo_WithValidData()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var newTodo = new
        {
            Title = "Test Todo",
            Description = "Test Description"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/todos", newTodo);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdTodo = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(createdTodo);
        Assert.Equal("Test Todo", createdTodo.Title);
        Assert.Equal("Test Description", createdTodo.Description);
        Assert.False(createdTodo.IsCompleted);
        Assert.True(createdTodo.Id > 0);
    }

    [Fact]
    public async Task GetById_ReturnsTodo_WhenTodoExists()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var newTodo = new { Title = "Find Me", Description = "Test" };
        var createResponse = await client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(createdTodo);

        // Act
        var response = await client.GetAsync($"/api/todos/{createdTodo.Id}");

        // Assert
        response.EnsureSuccessStatusCode();
        var todo = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(todo);
        Assert.Equal(createdTodo.Id, todo.Id);
        Assert.Equal("Find Me", todo.Title);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenTodoDoesNotExist()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/todos/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_UpdatesTodo_WhenTodoExists()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var newTodo = new { Title = "Original", Description = "Original Description" };
        var createResponse = await client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(createdTodo);

        var updateData = new
        {
            Title = "Updated Title",
            Description = "Updated Description",
            IsCompleted = true
        };

        // Act
        var response = await client.PutAsJsonAsync($"/api/todos/{createdTodo.Id}", updateData);

        // Assert
        response.EnsureSuccessStatusCode();
        var updatedTodo = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(updatedTodo);
        Assert.Equal("Updated Title", updatedTodo.Title);
        Assert.Equal("Updated Description", updatedTodo.Description);
        Assert.True(updatedTodo.IsCompleted);
        Assert.NotNull(updatedTodo.UpdatedAt);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenTodoDoesNotExist()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var updateData = new
        {
            Title = "Updated",
            Description = "Updated",
            IsCompleted = true
        };

        // Act
        var response = await client.PutAsJsonAsync("/api/todos/99999", updateData);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_DeletesTodo_WhenTodoExists()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var newTodo = new { Title = "Delete Me", Description = "Test" };
        var createResponse = await client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(createdTodo);

        // Act
        var response = await client.DeleteAsync($"/api/todos/{createdTodo.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify it's deleted
        var getResponse = await client.GetAsync($"/api/todos/{createdTodo.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenTodoDoesNotExist()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.DeleteAsync("/api/todos/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsAllTodos_AfterCreatingMultiple()
    {
        // Arrange
        await using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/todos", new { Title = "Todo 1", Description = "Desc 1" });
        await client.PostAsJsonAsync("/api/todos", new { Title = "Todo 2", Description = "Desc 2" });
        await client.PostAsJsonAsync("/api/todos", new { Title = "Todo 3", Description = "Desc 3" });

        // Act
        var response = await client.GetAsync("/api/todos");

        // Assert
        response.EnsureSuccessStatusCode();
        var todos = await response.Content.ReadFromJsonAsync<List<TodoItem>>();
        Assert.NotNull(todos);
        Assert.Equal(3, todos.Count);
    }
}
