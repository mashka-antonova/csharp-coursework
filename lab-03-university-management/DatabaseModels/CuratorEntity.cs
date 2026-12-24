namespace DatabaseModels;

public class CuratorEntity
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public GroupEntity Group { get; set; } = null!;
}