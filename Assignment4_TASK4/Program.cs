
/*1.Implementing a News Feed Application
  Hint: In this assignment, you will create a C# console application that demonstrates the use of delegates and events. 
You will create a NewsArticle class that represents a news article, a NewsArticleCollection class that represents a collection
of news articles, and a console application that uses the NewsArticleCollection class to filter news articles by category and 
notify subscribers when new articles are added to or removed from the collection */


using System;
using System.Collections.Generic;


class NewsArticle
{
    public int ArticleId { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public string Content { get; set; }


    public NewsArticle(int id, string title,
                       string category, string content)
    {
        ArticleId = id;
        Title = title;
        Category = category;
        Content = content;
    }


    public void Display()
    {
        Console.WriteLine("Article ID: " + ArticleId);
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Category: " + Category);
        Console.WriteLine("Content: " + Content);
        Console.WriteLine("--------------------------");
    }
}

delegate bool ArticleFilter(NewsArticle article);

class NewsArticleCollection
{
    private List<NewsArticle> articles =
        new List<NewsArticle>();


    public event Action<NewsArticle> ArticleAdded;
    public event Action<NewsArticle> ArticleRemoved;

    
    public void AddArticle(NewsArticle article)
    {
        articles.Add(article);

        Console.WriteLine("Article added successfully!");

       
        ArticleAdded?.Invoke(article);
    }

    
    public void RemoveArticle(int id)
    {
        NewsArticle article =
            articles.Find(a => a.ArticleId == id);

        if (article != null)
        {
            articles.Remove(article);

            Console.WriteLine("Article removed successfully!");

           
            ArticleRemoved?.Invoke(article);
        }
        else
        {
            Console.WriteLine("Article not found!");
        }
    }


    public void FilterArticles(ArticleFilter filter)
    {
        Console.WriteLine("\nFiltered News Articles:");

        foreach (NewsArticle article in articles)
        {
            if (filter(article))
            {
                article.Display();
            }
        }
    }

    public void DisplayAllArticles()
    {
        Console.WriteLine("\nAll News Articles:");

        foreach (NewsArticle article in articles)
        {
            article.Display();
        }
    }
}

class Program
{
  
    static void OnArticleAdded(NewsArticle article)
    {
        Console.WriteLine(
            "Notification: New article added - " +
            article.Title);
    }

    
    static void OnArticleRemoved(NewsArticle article)
    {
        Console.WriteLine(
            "Notification: Article removed - " +
            article.Title);
    }

    static void Main()
    {
       
        NewsArticleCollection news =
            new NewsArticleCollection();

        // Subscribe to events
        news.ArticleAdded += OnArticleAdded;
        news.ArticleRemoved += OnArticleRemoved;

       
        NewsArticle a1 = new NewsArticle(
            1, "India Wins Cricket Match",
            "Sports", "India won the final match.");

        NewsArticle a2 = new NewsArticle(
            2, "New Technology Released",
            "Technology", "A new technology was launched.");

        NewsArticle a3 = new NewsArticle(
            3, "Stock Market Updates",
            "Business", "Stock market prices increased.");

        NewsArticle a4 = new NewsArticle(
            4, "World Cup Highlights",
            "Sports", "Highlights of the cricket world cup.");

        // Add articles
        news.AddArticle(a1);
        news.AddArticle(a2);
        news.AddArticle(a3);
        news.AddArticle(a4);

       
        news.DisplayAllArticles();

     
        news.FilterArticles(
            article => article.Category == "Sports");

        
        news.RemoveArticle(2);

       
        news.DisplayAllArticles();

        Console.ReadLine();
    }
}

