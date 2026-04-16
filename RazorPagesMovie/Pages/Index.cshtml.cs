using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesMovie.Data;
using System.Linq;


namespace RazorPagesMovie.Pages;

public class IndexModel : PageModel
{
    private readonly IMovieRepo _repo;
    public IndexModel(IMovieRepo repo)
    {
        _repo = repo;
    }
    public IList<Models.Movie> Movie { get; set; } = new List<Models.Movie>();

    public async Task OnGetAsync()
    {
        Movie = (await _repo.GetAllAsync()).ToList();
    }
}