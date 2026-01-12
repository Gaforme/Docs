public class TextDocument : Document
{
    public string Content { get; set; }

    public TextDocument(string author, string content) : base(author)
    {
        Content = content;
    }

    public override void Render()
    {
        Console.WriteLine($"Text Document by {Author}:");
        Console.WriteLine(Content);
    }
}