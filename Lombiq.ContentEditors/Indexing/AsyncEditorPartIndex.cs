using YesSql.Indexes;

namespace Lombiq.ContentEditors.Indexing;

public class AsyncEditorPartIndex : MapIndex
{
    public int DocumentId { get; set; }
    public required string ContentItemId { get; set; }
    public required string AsyncEditorId { get; set; }
    public required string FilledEditorGroup { get; set; }
}
