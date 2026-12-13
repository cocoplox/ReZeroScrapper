using HtmlAgilityPack;

public class ReZeroWebScrapper
{
    private static string BASE_URL = "https://witchculttranslation.com/";
    private static string ARC_123 = BASE_URL + "table-of-content/";
    private Dictionary<int, string> _arcLink = new Dictionary<int, string>()
    {
        // Estos por alguna razón viven en esta url?
        {1, ARC_123},
        {2, ARC_123},
        {3, ARC_123},
    };

    private HtmlWeb _web;
    private HtmlDocument _doc;

    public ReZeroWebScrapper()
    {
        _web = new HtmlWeb();
        _doc = _web.Load(BASE_URL);
        
        FillArcLinks();
    }

    /// <summary>
    /// Itera sobre las url de los distintos arcos de forma ascendente, hasta que encuentra un 404,
    /// devuelve un diccionario donde la clave es el arco y el valor el link que lleva a sus capitulos.
    /// </summary>
    private void FillArcLinks()
    {
        int index = 4;
        while (true)
        {
            string url = BASE_URL + $"arc-{index}/";
            var doc = _web.Load(url);
            if (doc.DocumentNode.InnerText.Contains("Page not found"))
            {
                break;
            }
            
            _arcLink.Add(index, url);
            index++;
        }
    }

    public Dictionary<int, string> GetArcChapterLinks(int arc)
    {
        if (arc > _arcLink.Keys.Max())
        {
            throw new ArgumentException("Este arco no existe");
        }
        
        var doc = _web.Load(_arcLink[arc]);

        var chapterNodes = doc.DocumentNode.SelectNodes("//a[@href]")!
            .Where(l => l.InnerText.Trim().StartsWith("Chapter"))
            .ToDictionary(
                k => int.Parse(k.InnerText.Split("Chapter")[1].Split(":")[0].Trim()),
                v => v.Attributes.First().DeEntitizeValue!
                );
        return chapterNodes;
    }

    // TODO: Por hacer
    public Dictionary<int, string> GetArcChapterContent(int arc)
    {
        return default;
    }

    public String GetChapterRawString(int chapter, string link)
    {
        var doc = _web.Load(link);
        var raw = doc.DocumentNode.InnerText.Split("※　※　※　※　※　※　※　※　※　※　※　※")[1].Split("Translation Note:")[0];
        return raw;
    }
}