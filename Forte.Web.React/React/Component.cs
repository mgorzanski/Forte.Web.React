using System;
using System.Text.RegularExpressions;

namespace Forte.Web.React.React;

internal class Component : IReactComponent
{
    public string Path { get; }
    public object? Props { get; }
    public string ContainerId { get; }
    public string JsonContainerId { get; }
    public RenderingMode RenderingMode { get; }
    public ContainerOptions? ContainerOptions { get; }
    private static readonly Regex ValidId = new("^[A-Za-z0-9_-]+$", RegexOptions.Compiled);

    public Component(string path, object? props = null, RenderingMode renderingMode = RenderingMode.ClientAndServer, ContainerOptions? container = null)
    {
        Path = path;
        Props = props;
        RenderingMode = renderingMode;
        ContainerId = container?.Id == null
            ? Guid.NewGuid().ToString("n").Substring(0, 8)
            : ValidId.IsMatch(container.Id) ? container.Id
                : throw new ArgumentException($"Invalid container id '{container.Id}'.", nameof(container));
        JsonContainerId = ContainerId + "-json";
        ContainerOptions = container;
    }
}
