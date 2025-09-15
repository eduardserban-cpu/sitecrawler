using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace SiteCrawler;

public static class Program
{
    public static void Main()
    {
        string url, htmlTag;
        while (true)
        {
            Console.WriteLine("Enter url for crawling:");
            url = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter html tag for counting");
            htmlTag = Console.ReadLine() ?? string.Empty;

            if (!Regex.IsMatch(url, @"https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)"))
            {
                Console.WriteLine("Invalid url, please try again");
                continue;
            }

            break;
        }
        var crawlerData = new CrawlerData()
        {
            Url = url,
            Tag = htmlTag,
        };
        
        var thread = new Thread(GetHtmlAttributes);
        thread.Start(crawlerData);

    }

    private static void GetHtmlAttributes(object? data)
    {
        try
        {
            Console.WriteLine("Crawler thread started");

            if (data == null) return;
            var crawlerData = (CrawlerData)data;
            var web = new HtmlWeb();
            var doc = web.Load(crawlerData.Url);
            var htmlElements = doc.DocumentNode.QuerySelectorAll(crawlerData.Tag).ToList();
            Console.WriteLine($"Number of {crawlerData.Tag} tags in website: {htmlElements.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

public class CrawlerData
{
    public required string Url  { get; set; }
    
    public required string Tag  { get; set; }
}