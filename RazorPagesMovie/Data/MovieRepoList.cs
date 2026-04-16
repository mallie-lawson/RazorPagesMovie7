using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;

namespace RazorPagesMovie.Data;

public class MovieRepoList : IMovieRepo
{
    private readonly List<RazorPagesMovie.Models.Movie> _movies;

    public MovieRepoList()
    {
        _movies = new List<Models.Movie>
        {
            new Models.Movie { Id = 1, Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989-2-12"), Genre = "Romantic Comedy", Price = 7.99M, Rank = 1, Rating = "R" },
            new Models.Movie { Id = 2, Title = "Ghostbusters ", ReleaseDate = DateTime.Parse("1984-3-13"), Genre = "Comedy", Price = 8.99M, Rank = 2, Rating = "PG" },
            new Models.Movie { Id = 3, Title = "Ghostbusters 2", ReleaseDate = DateTime.Parse("1986-2-23"), Genre = "Comedy", Price = 9.99M, Rank = 3, Rating = "PG" },
            new Models.Movie { Id = 4, Title = "Rio Bravo", ReleaseDate = DateTime.Parse("1959-4-15"), Genre = "Western", Price = 3.99M, Rank = 4, Rating = "PG" },
            new Models.Movie { Id = 5, Title = "Gladiator", ReleaseDate = DateTime.Parse("2000-5-5"), Genre = "Action", Price = 10.99M, Rank = 5, Rating = "R" }
        };
    }

    public async Task AddMovieAsync(Movie movie)
    {
        movie.Id = _movies.Any() ? _movies.Max(m => m.Id) + 1 : 1;
        _movies.Add(movie);
        await Task.CompletedTask;
    }

    public async Task DeleteMovieAsync(int id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);

        if (movie != null)
        {
            _movies.Remove(movie);
        }

        await Task.CompletedTask;
    }

    public IEnumerable<RazorPagesMovie.Models.Movie> GetAll()
    {
        return _movies.OrderBy(m => m.Rank).ThenBy(m => m.Title).ToList();
    }

    public async Task<IEnumerable<RazorPagesMovie.Models.Movie>> GetAllAsync()
    {
        return await Task.FromResult(_movies.OrderBy(m => m.Rank).ThenBy(m => m.Title).ToList());
    }

    public RazorPagesMovie.Models.Movie? GetById(int id)
    {
        return _movies.FirstOrDefault(m => m.Id == id);
    }

    public async Task<RazorPagesMovie.Models.Movie?> GetByIdAsync(int id)
    {
        return await Task.FromResult(_movies.FirstOrDefault(m => m.Id == id));
    }

    public async Task UpdateMovieAsync(Movie movie)
    {
        var existing = _movies.FirstOrDefault(m => m.Id == movie.Id);

        if (existing != null)
        {
            existing.Title = movie.Title;
            existing.ReleaseDate = movie.ReleaseDate;
            existing.Genre = movie.Genre;
            existing.Price = movie.Price;
            existing.Rating = movie.Rating;
            existing.Rank = movie.Rank;
            existing.PictureUri = movie.PictureUri;
        }

        await Task.CompletedTask;
    }
}
