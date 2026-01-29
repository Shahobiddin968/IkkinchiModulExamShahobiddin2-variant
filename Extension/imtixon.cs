// Extension
MovieDto Extensions
public static class MovieDtoExtensions
{
    // DurationMinutes → soat
    public static double GetDurationInHours(this MovieDto movie)
    {
        return Math.Round(movie.DurationMinutes / 60.0, 2);
    }
}

List<MovieDto> Extensions
public static class MovieListExtensions
{
    // barcha filmlar daromadi yig'indisi
    public static long GetTotalBoxOfficeEarnings(this List<MovieDto> movies)
    {
        return movies.Sum(x => x.BoxOfficeEarnings);
    }
}