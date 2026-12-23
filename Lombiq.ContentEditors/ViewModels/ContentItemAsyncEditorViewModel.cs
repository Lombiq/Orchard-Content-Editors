namespace Lombiq.ContentEditors.ViewModels;

public class ContentItemAsyncEditorViewModel
{
    public required string ProviderName { get; set; }
    public required string ContentType { get; set; }
    public required string? ContentItemId { get; set; }
}
