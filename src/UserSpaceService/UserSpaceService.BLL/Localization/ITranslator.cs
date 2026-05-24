namespace UserSpaceService.BLL.Localization;

public interface ITranslator
{
    string Get(string key, params object[] args);
}
