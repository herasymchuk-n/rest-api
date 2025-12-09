using Domain.Entities;
using System;
using System.Collections.Generic;

namespace Tests.Common;

public static class TestData
{

    public static Author CreateAuthor1() => Author.Create("J.K. Rowling");
    public static Author CreateAuthor2() => Author.Create("George Orwell");
    public static Author CreateAuthor3() => Author.Create("Jane Austen");

    public static Genre CreateGenre1() => Genre.Create("Fantasy");
    public static Genre CreateGenre2() => Genre.Create("Science Fiction");
    public static Genre CreateGenre3() => Genre.Create("Romance");

    public static Publisher CreatePublisher1() => Publisher.Create("Penguin Books");
    public static Publisher CreatePublisher2() => Publisher.Create("HarperCollins");
    public static Publisher CreatePublisher3() => Publisher.Create("Simon & Schuster");

    public static Status CreateStatus1() => Status.Create("Available");
    public static Status CreateStatus2() => Status.Create("Out of Stock");
    public static Status CreateStatus3() => Status.Create("Coming Soon");

    public static Book CreateBook1(Guid publisherId, Guid statusId) =>
        Book.Create("Harry Potter and the Philosopher's Stone", publisherId, statusId);

    public static Book CreateBook2(Guid publisherId, Guid statusId) =>
        Book.Create("1984", publisherId, statusId);

    public static Book CreateBook3(Guid publisherId, Guid statusId) =>
        Book.Create("Pride and Prejudice", publisherId, statusId);

    public static Rating CreateRating1(Guid bookId) => Rating.Create(10, bookId);
    public static Rating CreateRating2(Guid bookId) => Rating.Create(9, bookId);
    public static Rating CreateRating3(Guid bookId) => Rating.Create(8, bookId);
}
