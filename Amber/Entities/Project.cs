using SapphireOrm.Entities;

namespace Amber.Entities
{
    [Entity("holiday.Project")]
    public sealed class Project
    {
        [Bind("userId")] public int Id { get; init; }
        [Bind("name")] public string Name { get; init; } = null!;
        [Bind("isPrivate")] public bool IsPrivate { get; init; }
    }
}