using System.Text.Json;

var Person = new Person { Name = "Anna", Age = 30 };

//string[] roles = {"Admin", "teacher", "designer", "editor"};

var User = new User {Id = 7 ,Name = "shahad" , IsActive = true , Roles = ["Designer"]};
 



// Serialisera användarobjektet till JSON
string jsonString = JsonSerializer.Serialize(Person);
Console.WriteLine(jsonString);

string jsonStringuser = JsonSerializer.Serialize(User);

Console.WriteLine(jsonStringuser);

// Deserialisera JSON tillbaka till ett användarobjekt
Person? deserializedPerson = JsonSerializer.Deserialize<Person>(jsonString);
Console.WriteLine($"Name: {deserializedPerson?.Name}, Age: {deserializedPerson?.Age}" );

User deserializedUser = JsonSerializer.Deserialize<User>(jsonStringuser);
//Console.WriteLine($"Id : {deserializedUser.Id}, Name : {deserializedUser.Name},IsActive :{deserializedUser.IsActive}, Roles : {deserializedUser.Roles.}");

//Console.WriteLine(JsonSerializer.Serialize(deserializedUser));

Console.WriteLine($"Id: {deserializedUser.Id}, Name: {deserializedUser.Name}, IsActive: {deserializedUser.IsActive}");

foreach (var role in deserializedUser.Roles)
{
    Console.WriteLine($"Role: {role}");
}


public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string? Name { get; set; }

    public bool IsActive {get;set;} = true;

    public string[] Roles { get; set; } = [];
}