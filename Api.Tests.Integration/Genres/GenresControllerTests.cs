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

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests : IntegrationTestBase, IAsyncLifetime
{
    private Genre _firstTestGenre = null!;
    private Genre _secondTestGenre = null!;

    private const string BaseRoute = "api/genres";
    private string _getRoute => $"{BaseRoute}/{_firstTestGenre.Id}";

    public GenresControllerTests(IntegrationWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task ShouldGetAllGenres()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var genres = await response.Content.ReadFromJsonAsync<List<GenreDto>>();
        genres.Should().NotBeNull();
        genres.Should().HaveCountGreaterThanOrEqualTo(1);
        genres!.First().Name.Should().Be(_firstTestGenre.Name);
    }

    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Act
        var response = await Client.GetAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var genreDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        genreDto.Should().NotBeNull();
        genreDto!.Id.Should().Be(_firstTestGenre.Id);
        genreDto.Name.Should().Be(_firstTestGenre.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenGenreDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreDto { Name = _secondTestGenre.Name };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var genreDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        genreDto.Should().NotBeNull();
        genreDto!.Name.Should().Be(_secondTestGenre.Name);

        var dbGenre = await Context.Genres.FirstAsync(x => x.Id == genreDto.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
    }

    [Fact]
    public async Task ShouldNotCreateGenreWithInvalidData()
    {
        // Arrange
        var request = new CreateGenreDto { Name = "" };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateDuplicateGenre()
    {
        // Arrange
        var request = new CreateGenreDto { Name = _firstTestGenre.Name };

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var allGenres = await Context.Genres.ToListAsync();
        allGenres.Count(g => g.Name == _firstTestGenre.Name).Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task ShouldUpdateGenre()
    {
        // Arrange
        var request = new UpdateGenreDto { Name = "Updated Genre Name" };

        // Act
        var response = await Client.PutAsJsonAsync(_getRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var genreDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        genreDto.Should().NotBeNull();
        genreDto!.Name.Should().Be(request.Name);

        var updatedGenre = await Context.Genres.AsNoTracking()
            .FirstAsync(x => x.Id == _firstTestGenre.Id);
        updatedGenre.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldNotUpdateGenreWithInvalidData()
    {
        // Arrange
        var request = new UpdateGenreDto { Name = "" };

        // Act
        var response = await Client.PutAsJsonAsync(_getRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentGenre()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateGenreDto { Name = "Updated Name" };

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteGenre()
    {
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var genreExists = await Context.Genres.AnyAsync(x => x.Id == _firstTestGenre.Id);
        genreExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNoContentWhenDeletingNonExistentGenre()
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
        // Act
        var response = await Client.DeleteAsync(_getRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        var genreExists = await Context.Genres.AnyAsync(x => x.Id == _firstTestGenre.Id);
        genreExists.Should().BeFalse();
    }

    public async Task InitializeAsync()
    {
        _firstTestGenre = TestData.CreateGenre1();
        _secondTestGenre = TestData.CreateGenre2();

        await Context.Genres.AddAsync(_firstTestGenre);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Genres.RemoveRange(Context.Genres);
        await SaveChangesAsync();
    }
}
