public class CreateBookRequest
{
    public string Title { get; set; }

    public DateTime ReleaseDate { get; set; }

    public int? AuthorId { get; set; }
}