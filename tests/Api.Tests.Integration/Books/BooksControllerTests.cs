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

    public BooksControllerTests(IntegrationWebApplicationFactory factory) : base(factory)
    {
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
    }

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

        var bookDto = await response.Content.ReadFromJsonAsync<BookDto>();
        bookDto.Should().NotBeNull();

        var dbBook = await Context.Books.FirstAsync(x => x.Id == bookDto!.Id);
        dbBook.Name.Should().Be(_secondTestBook.Name);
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

        var dbBook = await Context.Books.FindAsync(_firstTestBook.Id);
        dbBook.Should().NotBeNull();
        dbBook!.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldDeleteBook()
    {
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbBook = await Context.Books.FindAsync(_firstTestBook.Id);
        dbBook.Should().BeNull();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenBookDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        _testPublisher = Publisher.Create(0, "Test Publisher");
        _testStatus = Status.Create(0, "Available");

        await Context.Publishers.AddAsync(_testPublisher);
        await Context.Statuses.AddAsync(_testStatus);
        await SaveChangesAsync();

        _firstTestBook = Book.Create(0, "Test Book 1", _testPublisher.Id, _testStatus.Id);
        _secondTestBook = Book.Create(0, "Test Book 2", _testPublisher.Id, _testStatus.Id);

        await Context.Books.AddAsync(_firstTestBook);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Books.RemoveRange(Context.Books);
        Context.Publishers.RemoveRange(Context.Publishers);
        Context.Statuses.RemoveRange(Context.Statuses);
        await SaveChangesAsync();
    }
}
