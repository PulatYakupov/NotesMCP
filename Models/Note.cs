namespace NotesMCP.Models;

public class Note
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateOnly? DueDate { get; set; }
    public bool Done { get; set; }
}