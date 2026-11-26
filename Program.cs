using Microsoft.EntityFrameworkCore;
using NotesMCP.Data;

namespace NotesMCP;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContextFactory<NotesContext>
            (options => options.UseSqlite("Data Source=notes.db"));

        builder.Services.AddMcpServer().
            WithHttpTransport().
            WithToolsFromAssembly();
        
        var app = builder.Build();

        using (var db = app.Services.GetRequiredService<IDbContextFactory<NotesContext>>()
                                                .CreateDbContext())
        {
            db.Database.Migrate();
        }
      
        app.MapMcp();
        
        app.Run();
    }
}