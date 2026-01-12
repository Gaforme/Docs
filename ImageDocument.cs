public class ImageDocument : Document
{
    public string Resolution { get; set; }

    public ImageDocument(string author, string resolution) : base(author)
    {
        Resolution = resolution;
    }

    public override void Render()
    {
        Console.WriteLine($"Image Document by {Author}:");
        Console.WriteLine($"Rendering image with resolution: {Resolution}");
    }
}
