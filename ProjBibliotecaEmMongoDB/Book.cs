
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Diagnostics.Metrics;
using System.Xml.Linq;

public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    public string Title { get; set; }
    [BsonRepresentation(BsonType.ObjectId)]
    public string AuthorId { get; set; }
    public int Year { get; set; }

    public Book(string title, string authorId, int year)
    {
        Title = title;
        AuthorId = authorId;
        Year = year;
    }

    public override string? ToString()
    {
        return $"Id: {Id}\nTítulo: {Title}\nId Autor: {AuthorId}\nAno de Publicação: {Year}";
    }

}