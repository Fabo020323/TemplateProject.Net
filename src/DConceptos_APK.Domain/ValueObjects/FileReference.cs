namespace DConceptos_APK.Domain.ValueObjects;

using DConceptos_APK.Domain.Common;

public class FileReference : ValueObject
{
    public string FileUrl { get; private init; }
    public string FileName { get; private init; }
    public long FileSizeBytes { get; private init; }
    public DateTime UploadedAt { get; private init; }
    
    public FileReference(string fileUrl, string fileName, long fileSizeBytes, DateTime uploadedAt)
    {
        FileUrl = fileUrl;
        FileName = fileName;
        FileSizeBytes = fileSizeBytes;
        UploadedAt = uploadedAt;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FileUrl;
        yield return FileName;
        yield return FileSizeBytes;
        yield return UploadedAt;
    }
}