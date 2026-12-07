namespace QualityReview.Models;
public class Inspection

{
    public int Id { get; set; }
    public string? FileName { get; set; }

    public string? StoredFileName { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}