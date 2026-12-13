namespace ReZeroScrapper;

public class Program
{
    public static void Main(string[] args)
    {
        var scrapper = new ReZeroWebScrapper();
        var links = scrapper.GetArcChapterLinks(8);
        var raw = scrapper.GetChapterRawString(1, links[1]);
        Console.WriteLine("Test");
    }
}
