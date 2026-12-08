namespace Forte.Web.React.React;

public class ContainerOptions
{
    public string? Id { get; }
    public string? ClassName { get; }

    public ContainerOptions(string? id = null, string? className = null)
    {
        Id = id;
        ClassName = className;
    }
}
