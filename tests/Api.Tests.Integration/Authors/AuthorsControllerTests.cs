using System.Net;
using System.Net.Http.Json;
using Application.DTOs;
using Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration.Authors;

public class AuthorsControllerTests : IntegrationTestBase, IAsyncLifetime
{
    private readonly Author _firstTestAuthor = Author.Create(0, "Test Author 1");
    private readonly Author _secondTestAuthor = Author.Create(0, "Test Author 2");

    private const string BaseRoute = "api/authors";
    private string _getRoute => $"{BaseRoute}/{_firstTestAuthor.Id}";

    public AuthorsControllerTests(IntegrationWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAuthorById()
    {
        // Act
        var response = await Client.GetAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authorDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        authorDto.Should().NotBeNull();
        authorDto!.Id.Should().Be(_firstTestAuthor.Id);
        authorDto.Name.Should().Be(_firstTestAuthor.Name);
    }

    [Fact]
    public async Task ShouldGetAllAuthors()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>();
        authors.Should().NotBeNull();
        authors.Should().HaveCountGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task ShouldCreateAuthor()
    {
        // Arrange
        var request = new CreateAuthorDto { Name = _secondTestAuthor.Name };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var authorDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        authorDto.Should().NotBeNull();

        var dbAuthor = await Context.Authors.FirstAsync(x => x.Id == authorDto!.Id);
        dbAuthor.Name.Should().Be(_secondTestAuthor.Name);
    }

    [Fact]
    public async Task ShouldUpdateAuthor()
    {
        // Arrange
        var request = new UpdateAuthorDto { Name = "Updated Author Name" };

        // Act
        var response = await Client.PutAsJsonAsync(_getRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbAuthor = await Context.Authors.FindAsync(_firstTestAuthor.Id);
        dbAuthor.Should().NotBeNull();
        dbAuthor!.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldDeleteAuthor()
    {
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbAuthor = await Context.Authors.FindAsync(_firstTestAuthor.Id);
        dbAuthor.Should().BeNull();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenAuthorDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Authors.AddAsync(_firstTestAuthor);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Authors.RemoveRange(Context.Authors);
        await SaveChangesAsync();
    }
}
