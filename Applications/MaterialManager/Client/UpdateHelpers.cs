using HomagConnect.Base.Client;
using HomagConnect.Base.Contracts;
using HomagConnect.Base.Contracts.Exceptions;
using Newtonsoft.Json;

namespace HomagConnect.MaterialManager.Client
{
    internal static class UpdateHelpers
    {
        public static (Uri Uri, string Json) PrepareUpdatePayload(string baseRoute, string codeName, string code, object update)
        {
            if (update == null)
            {
                throw new ArgumentNullException(nameof(update));
            }

            var url = $"{baseRoute}?{codeName}={Uri.EscapeDataString(code)}";
            var json = JsonConvert.SerializeObject(update, SerializerSettings.Default);

            return (new Uri(url, UriKind.Relative), json);
        }

        public static (Uri Uri, string Json) PrepareKeyedUpdatePayload(string baseRoute, string code, object update)
        {
            if (update == null)
            {
                throw new ArgumentNullException(nameof(update));
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("The code must not be null or empty.", nameof(code));
            }

            var url = $"{baseRoute}/{Uri.EscapeDataString(code)}";
            var json = JsonConvert.SerializeObject(update, SerializerSettings.Default);

            return (new Uri(url, UriKind.Relative), json);
        }

        public static Task<T> SendMultipartPatchAsync<T>(HttpClient client, Uri uri, string json, FileReference[] fileReferences, string jsonPartName = "update")
        {
            return SendMultipartPatchAsync<T>(request => client.SendAsync(request), uri, json, fileReferences, jsonPartName);
        }

        public static async Task<T> SendMultipartPatchAsync<T>(Func<HttpRequestMessage, Task<HttpResponseMessage>> send, Uri uri, string json, FileReference[] fileReferences, string jsonPartName = "update")
        {
            if (fileReferences == null)
            {
                throw new ArgumentNullException(nameof(fileReferences));
            }

            var missingFile = fileReferences.FirstOrDefault(f => !f.FileInfo.Exists);
            if (missingFile != null)
            {
                throw new FileNotFoundException($"File '{missingFile.FileInfo.FullName}' was not found.");
            }

            var missingReference = fileReferences.FirstOrDefault(f => string.IsNullOrWhiteSpace(f.Reference));
            if (missingReference != null)
            {
                throw new ArgumentException($"Reference for file '{missingReference.FileInfo.FullName}' is missing.");
            }

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), uri);

            using var httpContent = new MultipartFormDataContent();

            httpContent.Add(new StringContent(json), jsonPartName);

            foreach (var fileReference in fileReferences)
            {
                var fileStream = fileReference.FileInfo.OpenRead();
                HttpContent streamContent = new StreamContent(fileStream);
                httpContent.Add(streamContent, fileReference.Reference, fileReference.FileInfo.Name);
            }

            request.Content = httpContent;

            var response = await send(request).ConfigureAwait(false);

            await response.EnsureSuccessStatusCodeWithDetailsAsync(request).ConfigureAwait(false);

            var result = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var responseObject = JsonConvert.DeserializeObject<T>(result, SerializerSettings.Default);

            return responseObject ?? throw new ProblemDetailsException
            {
                Title = $"Invalid or no result. Process returned null for {typeof(T).Name}!"
            };
        }
    }
}