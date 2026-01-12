public abstract class Document
{
    public string Author { get; set; }

    protected Document(string author)
    {
        Author = author;
    }

    public abstract void Render();
}