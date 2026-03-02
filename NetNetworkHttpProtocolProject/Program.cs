
using System.Net.Http.Json;

using HttpClient client = new HttpClient();

string uriApi = @"http://api.weatherapi.com/v1/current.json?key=26d8698dd8874259b1895558250212&lang=ru&q=Tula";

object? dataJson = await client.GetFromJsonAsync(uriApi, typeof(object));


Console.WriteLine(dataJson.ToString());
//if(dataJson is Person p)
//    Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Age: {p.Age}");


record Person(int Id, string Name, int Age);