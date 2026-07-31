namespace Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdateAt { get; private set; }

    private Department() { }

    public Department(string code, string name)
    {
        Id = Guid.NewGuid();
        Code = code.Trim().ToUpper();
        Name = name.Trim();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string code, string name)
    {
        Code = code.Trim().ToUpper();
        Name = Name.Trim();
        IsActive = true;
        UpdateAt = DateTime.UtcNow;
    }

    public void DeActivate()
    {
        IsActive = false;
        UpdateAt = DateTime.UtcNow;
    }

    public void Activite()
    {
        IsActive = true;
        UpdateAt = DateTime.UtcNow;
    }
}