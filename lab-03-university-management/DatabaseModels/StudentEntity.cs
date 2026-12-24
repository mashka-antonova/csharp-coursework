namespace DatabaseModels;

public class StudentEntity
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    public GroupEntity Group { get; set; } = null!;
}
