using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "NA"
                },
                new Movie
                {
                    Title = "No Time to Die",
                    ReleaseDate = DateTime.Parse("2021-10-08"),
                    Genre = "Action",
                    Rating = "PG-13",
                    Price = 12.99M
                },
                new Movie
                {
                    Title = "Superman",
                    ReleaseDate = DateTime.Parse("1978-12-15"),
                    Genre = "Action",
                    Rating = "PG",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Dead Poets Society",
                    ReleaseDate = DateTime.Parse("1989-06-02"),
                    Genre = "Drama",
                    Rating = "PG",
                    Price = 7.99M
                }
            );
            context.SaveChanges();
        }
    }
}