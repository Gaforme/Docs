class Program
{
    static void Main(string[] args)
    {
        List<Document> documents = new List<Document>();

        documents.Add(new TextDocument("Alice", "This is a simple text document."));

        documents.Add(new ImageDocument("Bob", "1920x1080"));

        foreach (var document in documents)
        {
            document.Render();
            Console.WriteLine();
        }
    }
}