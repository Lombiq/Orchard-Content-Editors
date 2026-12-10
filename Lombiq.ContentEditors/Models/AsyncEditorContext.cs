namespace Lombiq.ContentEditors.Models;

public class AsyncEditorContext<T>
{
    public required T Content { get; set; }
    public string? EditorGroup { get; set; }
    public string? AsyncEditorId { get; set; }
}
