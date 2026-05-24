namespace ChatNotifyService.BLL.Localization;

public interface ITranslator
{
    string Get(string key, params object[] args);

    string GetWithParams(string key, IDictionary<string, string> values);
}
