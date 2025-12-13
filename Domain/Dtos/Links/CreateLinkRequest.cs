namespace api.Domain.Dtos.Links;

public class CreateLinkRequest
{
    public required string FullLink { get; set; } = string.Empty;
    public string? CustomShortLink { get; set; }
}