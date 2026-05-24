namespace ChatNotifyService.BLL.Localization;

public interface ILanguageContext
{
    string Lang { get; set; }
}

public class LanguageContext : ILanguageContext
{
    public string Lang { get; set; } = "en";
}
