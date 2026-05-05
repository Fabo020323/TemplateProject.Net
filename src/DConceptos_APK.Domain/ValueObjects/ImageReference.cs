namespace DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Common;
public class ImageReference : ValueObject
{
    public string ImageUrl { get; private init; }
    public string? Description { get; private init; } = string.Empty;
    public DateTime UploadedAt { get; private init; }
    
    public ImageReference(string imageUrl, string? description, DateTime uploadedAt)
    {
        ImageUrl = imageUrl;
        Description = description;
        UploadedAt = uploadedAt;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return ImageUrl;
        yield return Description ?? string.Empty;
        yield return UploadedAt;
    }
}