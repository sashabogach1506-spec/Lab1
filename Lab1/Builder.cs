using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Lab1;

public record Article(string Title, string[] Authors, string Text, string Hash, bool HashValid);

public interface IArticleBuilder
{
    void SetTitle(string title);
    void SetAuthors(string[] authors);
    void SetText(string text);
    void SetHash(string hash);
    string Build();
}

public class JsonArticleBuilder : IArticleBuilder
{
    private string _title = "", _text = "", _hash = "";
    private string[] _authors = Array.Empty<string>();

    public void SetTitle(string title) => _title = title;
    public void SetAuthors(string[] authors) => _authors = authors;
    public void SetText(string text) => _text = text;
    public void SetHash(string hash) => _hash = hash;

    public static string ComputeHash(string text) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    public string Build()
    {
        bool valid = string.Equals(_hash, ComputeHash(_text), StringComparison.OrdinalIgnoreCase);
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // кириллица без \uXXXX
        };
        return JsonSerializer.Serialize(new Article(_title, _authors, _text, _hash, valid), options);
    }
}

// Директор: разбирает TXT и управляет строителем.
// Формат: 1-я строка - заголовок, 2-я - авторы через запятую,
// далее текст, последняя строка - SHA-256 текста.
public class ArticleDirector
{
    public string Construct(IArticleBuilder builder, string content)
    {
        var lines = content.Replace("\r\n", "\n").TrimEnd().Split('\n');
        if (lines.Length < 4)
            throw new FormatException("В файле должно быть минимум 4 строки.");

        builder.SetTitle(lines[0].Trim());
        builder.SetAuthors(lines[1].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
        builder.SetText(string.Join("\n", lines[2..^1]));
        builder.SetHash(lines[^1].Trim());
        return builder.Build();
    }
}

public static class BuilderDemo
{
    public static void Run()
    {
        Console.WriteLine("Путь к TXT (Enter - пример article.txt):");
        var path = Console.ReadLine()?.Trim().Trim('"');
        if (string.IsNullOrEmpty(path)) path = Path.Combine(AppContext.BaseDirectory, "article.txt");
        try
        {
            var content = File.ReadAllText(path);
            var json = new ArticleDirector().Construct(new JsonArticleBuilder(), content);
            var output = Path.ChangeExtension(path, ".json");
            File.WriteAllText(output, json);
            Console.WriteLine(json);

            var lines = content.Replace("\r\n", "\n").TrimEnd().Split('\n');
            var expected = JsonArticleBuilder.ComputeHash(string.Join("\n", lines[2..^1]));
            Console.WriteLine(expected.Equals(lines[^1].Trim(), StringComparison.OrdinalIgnoreCase)
                ? "Хеш-код корректен." : $"Хеш-код НЕВЕРЕН. Ожидался: {expected}");
            Console.WriteLine($"Сохранено: {output}");
        }
        catch (Exception e) when (e is IOException or FormatException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }
    }
}
