using System.Text.Json;

var Person = new Person { Name = "Anna", Age = 30 };

var User = new User {Id = 7 ,Name = "shahad"};

// Serialisera användarobjektet till JSON
string jsonString = JsonSerializer.Serialize(Person);
Console.WriteLine(jsonString);

string jsonStringuser = JsonSerializer.Serialize(User);

Console.WriteLine(jsonStringuser);

// Deserialisera JSON tillbaka till ett användarobjekt
Person? deserializedPerson = JsonSerializer.Deserialize<Person>(jsonString);
Console.WriteLine($"Name: {deserializedPerson?.Name}, Age: {deserializedPerson?.Age}");

User deserializedUser = JsonSerializer.Deserialize<User>(jsonStringuser);
Console.WriteLine($"Id : {deserializedUser.Id}, Name : {deserializedUser.Name})");

public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string? Name { get; set; }
}