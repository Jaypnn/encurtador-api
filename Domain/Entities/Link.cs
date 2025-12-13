namespace api.Domain.Entities;

public class Link (string fullLink, string shortLink)
{
    public Guid LinkId { get; set; } = Guid.NewGuid();
    public string FullLink { get; set; } =  fullLink;
    public string ShortLink { get; set; } = shortLink;

    public Guid UserId { get; set; }
    public User? User { get; set; }
}