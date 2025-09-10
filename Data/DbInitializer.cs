using PostingAppBackEnd.Models;

namespace PostingAppBackEnd.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) {
            return;
        }

        var foo = new User { Name = "Fischer" };
        var bar = new User { Name = "Bob" };

        db.Users.AddRange(foo, bar);

        db.Posts.AddRange(
            new Post { Title = "Foo", Content = "Fischer says hello world.", Author = foo },
            new Post { Title = "GraphQL Intro", Content = "GraphQL is a useful abstraction layer.", Author = foo },
            new Post { Title = "Bar", Content = "Bob says hello world.", Author = bar }
        );

        db.SaveChanges();
    }
}
