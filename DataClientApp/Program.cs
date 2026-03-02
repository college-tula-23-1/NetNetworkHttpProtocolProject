HttpClient client = new();

using var multipartFormContent = new MultipartFormDataContent();

multipartFormContent.Add(new StringContent("Denny"), "name");
multipartFormContent.Add(new StringContent("24"), "age");

var fileStreamContent = new StreamContent(File.OpenRead("book02.pdf"));
fileStreamContent.Headers.ContentType =
    new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
multipartFormContent.Add(fileStreamContent, "files", "book03.pdf");

using var response = await client.PostAsync("https://localhost:7167/mixed",
    multipartFormContent);


async Task FormPostAsync(HttpClient client)
{
    Dictionary<string, string> formData = new()
    {
        ["name"] = "Billy",
        ["email"] = "billy@gmail.com",
        ["age"] = "25"
    };

    HttpContent content = new FormUrlEncodedContent(formData);

    using var response = await client.PostAsync("https://localhost:7167/form", content);

    string responseContent = await response.Content.ReadAsStringAsync();

    Console.WriteLine(responseContent);
}

async Task ImagePostAsync(HttpClient client)
{
    string imageName = "image01.jpg";
    using var imageStream = File.OpenRead(imageName);

    HttpContent content = new StreamContent(imageStream);

    using var response = await client.PostAsync("https://localhost:7167/image", content);

    string contentString = await response.Content.ReadAsStringAsync();
    Console.WriteLine(contentString);
}

async Task FilePostAsync(HttpClient client)
{
    string fileName = "image01.jpg";

    using var multipartFormContent = new MultipartFormDataContent();

    var fileStreamContent = new StreamContent(File.OpenRead(fileName));
    fileStreamContent.Headers.ContentType
        = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

    multipartFormContent.Add(fileStreamContent, "file", "image001.jpg");

    using var response = await client.PostAsync("https://localhost:7167/files", multipartFormContent);

    string responseString = await response.Content.ReadAsStringAsync();
    Console.WriteLine(responseString);

}

async Task FilesPostAsync(HttpClient client)
{
    var files = new string[] { "book01.djvu", "image01.jpg", "book02.pdf" };

    using var multipartFormContent = new MultipartFormDataContent();

    foreach (var file in files)
    {
        var fileStreamContent = new StreamContent(File.OpenRead(file));
        fileStreamContent.Headers.ContentType
            = new System.Net.Http.Headers.MediaTypeHeaderValue("multipart/mixed");
        multipartFormContent.Add(fileStreamContent, "file", file);
    }

    using var response = await client.PostAsync("https://localhost:7167/files", multipartFormContent);

    string responseContent = await response.Content.ReadAsStringAsync();
    Console.WriteLine(responseContent);
}