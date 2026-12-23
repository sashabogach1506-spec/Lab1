namespace Lab1;

public interface IAudioTrack { string Language { get; } }
public interface ISubtitles { string Language { get; } }

public class RussianAudio : IAudioTrack { public string Language => "Русский"; }
public class RussianSubtitles : ISubtitles { public string Language => "Русский"; }
public class EnglishAudio : IAudioTrack { public string Language => "English"; }
public class EnglishSubtitles : ISubtitles { public string Language => "English"; }
public class GermanAudio : IAudioTrack { public string Language => "Deutsch"; }
public class GermanSubtitles : ISubtitles { public string Language => "Deutsch"; }

public interface ILanguageFactory
{
    IAudioTrack CreateAudio();
    ISubtitles CreateSubtitles();
}

public class RussianFactory : ILanguageFactory
{
    public IAudioTrack CreateAudio() => new RussianAudio();
    public ISubtitles CreateSubtitles() => new RussianSubtitles();
}
public class EnglishFactory : ILanguageFactory
{
    public IAudioTrack CreateAudio() => new EnglishAudio();
    public ISubtitles CreateSubtitles() => new EnglishSubtitles();
}
public class GermanFactory : ILanguageFactory
{
    public IAudioTrack CreateAudio() => new GermanAudio();
    public ISubtitles CreateSubtitles() => new GermanSubtitles();
}

public class MovieOrder
{
    public string Title { get; }
    public IAudioTrack Audio { get; private set; } = null!;
    public ISubtitles Subtitles { get; private set; } = null!;

    public MovieOrder(string title, ILanguageFactory factory)
    {
        Title = title;
        SetLanguage(factory);
    }

    // Смена дорожки или субтитров всегда меняет оба файла сразу
    public void ChangeAudio(ILanguageFactory factory) => SetLanguage(factory);
    public void ChangeSubtitles(ILanguageFactory factory) => SetLanguage(factory);

    private void SetLanguage(ILanguageFactory factory)
    {
        Audio = factory.CreateAudio();
        Subtitles = factory.CreateSubtitles();
    }

    public override string ToString() =>
        $"Фильм: {Title} | звук: {Audio.Language} | субтитры: {Subtitles.Language}";
}

public static class CinemaDemo
{
    private static readonly string[] Movies = { "Матрица", "Начало", "Интерстеллар" };

    public static void Run()
    {
        int movie = Choose("Выберите фильм", Movies);
        if (movie < 0) return;
        var factory = ChooseLanguage();
        if (factory == null) return;
        var order = new MovieOrder(Movies[movie], factory);

        while (true)
        {
            Console.WriteLine(order);
            int action = Choose("Действие", new[] { "Сменить звуковую дорожку", "Сменить субтитры", "Оформить заказ" });
            if (action is < 0 or 2) break;
            var next = ChooseLanguage();
            if (next == null) break;
            if (action == 0) order.ChangeAudio(next); else order.ChangeSubtitles(next);
        }
        Console.WriteLine($"Заказ оформлен. {order}");
    }

    private static ILanguageFactory? ChooseLanguage() =>
        Choose("Язык", new[] { "Русский", "English", "Deutsch" }) switch
        {
            0 => new RussianFactory(),
            1 => new EnglishFactory(),
            2 => new GermanFactory(),
            _ => null
        };

    // Возвращает индекс или -1, если ввод закончился
    private static int Choose(string prompt, string[] items)
    {
        while (true)
        {
            Console.WriteLine($"{prompt}: " + string.Join(", ", items.Select((x, i) => $"{i + 1} - {x}")));
            var line = Console.ReadLine();
            if (line == null) return -1;
            if (int.TryParse(line, out int n) && n >= 1 && n <= items.Length) return n - 1;
        }
    }
}
