using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using NotesMCP.Data;
using NotesMCP.Models;

namespace NotesMCP.NotesMCP;

[McpServerToolType]
public class NotesMcpTools
{
    [McpServerTool, Description("Добавить заметку. dueDate в формате DD-MM-YYYY, можно не указывать.")]
    public async Task<string> CreateNote(
        IDbContextFactory<NotesContext> dbFactory, string text, string? dueDate = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync(); //db - это NotesContext
        var note = new Note {Text = text};
        
        if(DateOnly.TryParse(dueDate, out var date))
            note.DueDate = date;
        db.Notes.Add(note);
        await db.SaveChangesAsync();
        
        return $"Добавлена заметка #{note.Id}";
    }

    [McpServerTool, Description("Показать невыполненные заметки. from и to в формате YYYY-MM-DD, оба необязательные.")]
    public static async Task<string> ListNotes(
        IDbContextFactory<NotesContext> dbFactory, string? fromDate = null, string? toDate = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var uncompletedNote = db.Notes.Where(note => !note.Done);

        if (DateOnly.TryParse(fromDate, out var from))
        {
            uncompletedNote = uncompletedNote.Where(note => note.DueDate >= from);
        }
        
        if (DateOnly.TryParse(toDate, out var t))
        {
            uncompletedNote = uncompletedNote.Where(note => note.DueDate <= t);
        }

        var uncompletedNotes = await uncompletedNote.OrderBy(note => note.DueDate).ToListAsync();
        
        if (uncompletedNotes.Count == 0)
            return "Заметок нет";
        
        return string.Join("\n", uncompletedNotes.Select(
                note => $"#{note.Id} [{note.DueDate?.ToString() ?? "без даты"}] {note.Text}"
            ));
    }

    [McpServerTool, Description("Отметить заметку выполненной по её id.")]
    public static async Task<string> CompleteNote(IDbContextFactory<NotesContext> dbFactory, int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var note = await db.Notes.FindAsync(id);

        if (note is null)
            return "Такой заметки нет";
        
        note.Done = true;
        
        await db.SaveChangesAsync();
        
        return $"Заметка #{{id}} выполнена";
    }

    [McpServerTool, Description("Удалить заметку по её id")]
    public static async Task<string> DeleteNote(IDbContextFactory<NotesContext> dbFactory, int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var note = await db.Notes.FindAsync(id);
        
        if (note is null)
            return "Такой заметки нет";
        db.Remove(note);

        await db.SaveChangesAsync();
        return $"Заметка #{id} удалена";
    }
}