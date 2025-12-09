using System;
using System.Collections.Generic;
using System.Linq;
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
    private Author _firstTestAuthor = null!;
    private Author _secondTestAuthor = null!;

    private const string BaseRoute = "api/authors";
    private string _getRoute => $"{BaseRoute}/{_firstTestAuthor.Id}";

    public AuthorsControllerTests(IntegrationWebApplicationFactory factory) : base(factory) { }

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
        authors!.First().Name.Should().Be(_firstTestAuthor.Name);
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
    public async Task ShouldReturnNotFoundWhenAuthorDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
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
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var authorDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        authorDto.Should().NotBeNull();
        authorDto!.Name.Should().Be(_secondTestAuthor.Name);

        var dbAuthor = await Context.Authors.FirstAsync(x => x.Id == authorDto.Id);
        dbAuthor.Name.Should().Be(_secondTestAuthor.Name);
    }

    [Fact]
    public async Task ShouldNotCreateAuthorWithInvalidData()
    {
        // Arrange
        var request = new CreateAuthorDto { Name = "" };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateDuplicateAuthor()
    {
        // Arrange
        var request = new CreateAuthorDto { Name = _firstTestAuthor.Name };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var newAuthor = await response.Content.ReadFromJsonAsync<AuthorDto>();
        newAuthor!.Name.Should().Be(_firstTestAuthor.Name);

        var allAuthors = await Context.Authors.ToListAsync();
        allAuthors.Count(a => a.Name == _firstTestAuthor.Name).Should().BeGreaterThanOrEqualTo(1);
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

        var authorDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        authorDto!.Name.Should().Be(request.Name);

        await Context.Entry(_firstTestAuthor).ReloadAsync();
        _firstTestAuthor.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        // Arrange
        var request = new UpdateAuthorDto { Name = "" };

        // Act
        var response = await Client.PutAsJsonAsync(_getRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentAuthor()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateAuthorDto { Name = "Updated Name" };

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteAuthor()
    {
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var authorExists = await Context.Authors.AnyAsync(x => x.Id == _firstTestAuthor.Id);
        authorExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNoContentWhenDeletingNonExistentAuthor()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task ShouldHandleCascadeDelete()
    {
        // Arrange
        var publisher = TestData.CreatePublisher1();
        var status = TestData.CreateStatus1();
        var book = TestData.CreateBook1(publisher.Id, status.Id);

        await Context.Publishers.AddAsync(publisher);
        await Context.Statuses.AddAsync(status);
        await SaveChangesAsync();
        await Context.Books.AddAsync(book);
        await SaveChangesAsync();

        var authorBook = new AuthorBook { AuthorId = _firstTestAuthor.Id, BookId = book.Id };
        await Context.AuthorBooks.AddAsync(authorBook);
        await SaveChangesAsync();

        // Act
        var deleteResponse = await Client.DeleteAsync(_getRoute);

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var authorExists = await Context.Authors.AnyAsync(x => x.Id == _firstTestAuthor.Id);
        authorExists.Should().BeFalse();

        var bookExists = await Context.Books.AnyAsync(x => x.Id == book.Id);
        bookExists.Should().BeTrue();
    }

    public async Task InitializeAsync()
    {
        _firstTestAuthor = TestData.CreateAuthor1();
        _secondTestAuthor = TestData.CreateAuthor2();
        await Context.Authors.AddAsync(_firstTestAuthor);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Authors.RemoveRange(Context.Authors);
        Context.AuthorBooks.RemoveRange(Context.AuthorBooks);
        Context.Books.RemoveRange(Context.Books);
        Context.Publishers.RemoveRange(Context.Publishers);
        Context.Statuses.RemoveRange(Context.Statuses);
        await SaveChangesAsync();
    }
}
