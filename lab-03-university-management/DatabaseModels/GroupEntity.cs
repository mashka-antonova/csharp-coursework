namespace DatabaseModels;

public class GroupEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; }

    public List<StudentEntity> Students { get; set; } = new List<StudentEntity>();
    public CuratorEntity? Curator { get; set; }
}
