using Microsoft.EntityFrameworkCore;
using NotesMCP.Models;

namespace NotesMCP.Data;

public class NotesContext(DbContextOptions<NotesContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();
}