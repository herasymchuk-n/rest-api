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

namespace Api.Tests.Integration.Books;

public class BooksControllerTests : IntegrationTestBase, IAsyncLifetime
{
    private Publisher _testPublisher = null!;
    private Status _testStatus = null!;
    private Book _firstTestBook = null!;
    private Book _secondTestBook = null!;

    private const string BaseRoute = "api/books";
    private string _getRoute => $"{BaseRoute}/{_firstTestBook.Id}";

    public BooksControllerTests(IntegrationWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task ShouldGetAllBooks()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>();
        books.Should().NotBeNull();
        books.Should().HaveCountGreaterThanOrEqualTo(1);
        books!.First().Name.Should().Be(_firstTestBook.Name);
    }

    [Fact]
    public async Task ShouldGetBookById()
    {
        // Act
        var response = await Client.GetAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var bookDto = await response.Content.ReadFromJsonAsync<BookDto>();
        bookDto.Should().NotBeNull();
        bookDto!.Id.Should().Be(_firstTestBook.Id);
        bookDto.Name.Should().Be(_firstTestBook.Name);
        bookDto.PublisherId.Should().Be(_testPublisher.Id);
        bookDto.StatusId.Should().Be(_testStatus.Id);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenBookDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateBook()
    {
        // Arrange
        var request = new CreateBookDto
        {
            Name = _secondTestBook.Name,
            PublisherId = _testPublisher.Id,
            StatusId = _testStatus.Id
        };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var bookDto = await response.Content.ReadFromJsonAsync<BookDto>();
        bookDto.Should().NotBeNull();
        bookDto!.Name.Should().Be(_secondTestBook.Name);

        var dbBook = await Context.Books.FirstAsync(x => x.Id == bookDto.Id);
        dbBook.Name.Should().Be(_secondTestBook.Name);
        dbBook.PublisherId.Should().Be(_testPublisher.Id);
        dbBook.StatusId.Should().Be(_testStatus.Id);
    }

    [Fact]
    public async Task ShouldNotCreateBookWithInvalidData()
    {
        // Arrange
        var request = new CreateBookDto
        {
            Name = "",
            PublisherId = _testPublisher.Id,
            StatusId = _testStatus.Id
        };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateDuplicateBook()
    {
        // Arrange
        var request = new CreateBookDto
        {
            Name = _firstTestBook.Name,
            PublisherId = _testPublisher.Id,
            StatusId = _testStatus.Id
        };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var allBooks = await Context.Books.ToListAsync();
        allBooks.Count(b => b.Name == _firstTestBook.Name).Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateBook()
    {
        // Arrange
        var request = new UpdateBookDto
        {
            Name = "Updated Book Name",
            PublisherId = _testPublisher.Id,
            StatusId = _testStatus.Id
        };

        // Act
        var response = await Client.PutAsJsonAsync(_getRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var bookDto = await response.Content.ReadFromJsonAsync<BookDto>();
        bookDto!.Name.Should().Be(request.Name);

        var updatedBook = await Context.Books.AsNoTracking()
            .FirstAsync(x => x.Id == _firstTestBook.Id);
        updatedBook.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentBook()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateBookDto
        {
            Name = "Updated Name",
            PublisherId = _testPublisher.Id,
            StatusId = _testStatus.Id
        };

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteBook()
    {
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var bookExists = await Context.Books.AnyAsync(x => x.Id == _firstTestBook.Id);
        bookExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNoContentWhenDeletingNonExistentBook()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public async Task InitializeAsync()
    {
        _testPublisher = TestData.CreatePublisher1();
        _testStatus = TestData.CreateStatus1();

        await Context.Publishers.AddAsync(_testPublisher);
        await Context.Statuses.AddAsync(_testStatus);
        await SaveChangesAsync();

        _firstTestBook = TestData.CreateBook1(_testPublisher.Id, _testStatus.Id);
        _secondTestBook = TestData.CreateBook2(_testPublisher.Id, _testStatus.Id);

        await Context.Books.AddAsync(_firstTestBook);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.AuthorBooks.RemoveRange(Context.AuthorBooks);
        Context.Authors.RemoveRange(Context.Authors);
        Context.Books.RemoveRange(Context.Books);
        Context.Publishers.RemoveRange(Context.Publishers);
        Context.Statuses.RemoveRange(Context.Statuses);
        await SaveChangesAsync();
    }
}
