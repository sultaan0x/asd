// See https://aka.ms/new-console-template for more information
// Guid id = Guid.NewGuid();
// System.Console.WriteLine(id);

using asd;

User user= new User()
{
    Name = "Ade", 
};

Console.WriteLine($"{user.Id}\t{user.Name}\t{user.IsDeleted}\t{user.DateCreated}");
