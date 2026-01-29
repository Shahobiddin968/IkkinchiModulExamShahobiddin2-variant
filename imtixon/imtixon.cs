
// DTOs
public class MovieDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Director { get; set; }
    public int DurationMinutes { get; set; }
    public double Rating { get; set; }
    public long BoxOfficeEarnings { get; set; }
    public DateTime ReleaseDate { get; set; }
}
 // Services
public class MovieService
{
    private readonly List<Movie> _movies = new();

    // CREATE
    public void Add(MovieDto dto)
    {
        _movies.Add(new Movie
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Director = dto.Director,
            DurationMinutes = dto.DurationMinutes,
            Rating = dto.Rating,
            BoxOfficeEarnings = dto.BoxOfficeEarnings,
            ReleaseDate = dto.ReleaseDate
        });
    }

    // READ
    public List<MovieDto> GetAll()
    {
        return _movies.Select(ToDto).ToList();
    }

    // UPDATE
    public void Update(Guid id, MovieDto dto)
    {
        var movie = _movies.FirstOrDefault(x => x.Id == id);
        if (movie == null) return;

        movie.Title = dto.Title;
        movie.Director = dto.Director;
        movie.DurationMinutes = dto.DurationMinutes;
        movie.Rating = dto.Rating;
        movie.BoxOfficeEarnings = dto.BoxOfficeEarnings;
        movie.ReleaseDate = dto.ReleaseDate;
    }

    // DELETE
    public void Delete(Guid id)
    {
        var movie = _movies.FirstOrDefault(x => x.Id == id);
        if (movie != null)
            _movies.Remove(movie);
    }

    // 1
    public List<MovieDto> GetAllMoviesByDirector(string director)
    {
        return _movies
            .Where(x => x.Director.Equals(director, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    // 2
    public MovieDto GetTopRatedMovie()
    {
        return _movies
            .OrderByDescending(x => x.Rating)
            .Select(ToDto)
            .FirstOrDefault();
    }

    // 3
    public List<MovieDto> GetMoviesReleasedAfterYear(int year)
    {
        return _movies
            .Where(x => x.ReleaseDate.Year > year)
            .Select(ToDto)
            .ToList();
    }

    // 4
    public MovieDto GetHighestGrosingMovie()
    {
        return _movies
            .OrderByDescending(x => x.BoxOfficeEarnings)
            .Select(ToDto)
            .FirstOrDefault();
    }

    // 5
    public List<MovieDto> SearchMoviesByTitle(string keyword)
    {
        return _movies
            .Where(x => x.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    // 6
    public List<MovieDto> GetMoviesWithinDurationRange(int minMinutes, int maxMinutes)
    {
        return _movies
            .Where(x => x.DurationMinutes >= minMinutes && x.DurationMinutes <= maxMinutes)
            .Select(ToDto)
            .ToList();
    }

    // 7
    public long GetTotalBoxOfficeEarningsByDirector(string director)
    {
        return _movies
            .Where(x => x.Director.Equals(director, StringComparison.OrdinalIgnoreCase))
            .Sum(x => x.BoxOfficeEarnings);
    }

    // 8
    public List<MovieDto> GetMoviesSortedByRating()
    {
        return _movies
            .OrderByDescending(x => x.Rating)
            .Select(ToDto)
            .ToList();
    }

    // 9
    public List<MovieDto> GetRecentMovies(int years)
    {
        var fromDate = DateTime.Now.AddYears(-years);

        return _movies
            .Where(x => x.ReleaseDate >= fromDate)
            .Select(ToDto)
            .ToList();
    }

    private MovieDto ToDto(Movie movie)
    {
        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Director = movie.Director,
            DurationMinutes = movie.DurationMinutes,
            Rating = movie.Rating,
            BoxOfficeEarnings = movie.BoxOfficeEarnings,
            ReleaseDate = movie.ReleaseDate
        };
    }
}
