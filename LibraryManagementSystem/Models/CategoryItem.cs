namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a node in the hierarchical book category tree.
    /// </summary>
    public class CategoryItem
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ParentId { get; set; }
        public string IconKey { get; set; } = "folder";
        public string Description { get; set; } = string.Empty;

        public override string ToString() => Name;
    }
}
