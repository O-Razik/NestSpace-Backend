using System.Text.Json;
using Google.Apis.Auth;

namespace UserSpaceService.BLL.Helpers;

public class GoogleTokenValidator(HttpClient httpClient) : IExternalTokenValidator
{
    public async Task<(string? ProviderUserId, string? Email)> ValidateAsync(string token)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(token);
            if (payload?.Subject != null)
                return (payload.Subject, payload.Email);
        }
        catch
        {
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                "https://www.googleapis.com/oauth2/v3/userinfo");
            request.Headers.Authorization = new("Bearer", token);

            var response = await httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return (null, null);
            }

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var doc =  await JsonDocument.ParseAsync(stream);

            var sub = doc.RootElement.TryGetProperty("sub", out var subEl)
                ? subEl.GetString() : null;
            var email = doc.RootElement.TryGetProperty("email", out var emailEl)
                ? emailEl.GetString() : null;

            return (sub, email);
        }
        catch
        {
            return (null, null);
        }
    }
}
