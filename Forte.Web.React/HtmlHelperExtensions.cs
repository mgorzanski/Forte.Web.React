using Forte.Web.React.React;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

#if NET48
using System.Web.Mvc;
using System.Web;
#endif

#if NET6_0_OR_GREATER
using System.Threading.Tasks;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
#endif

namespace Forte.Web.React;

public static class HtmlHelperExtensions
{
    private static Task<string> RenderToStringAsync(IReactService reactService, string componentName,
        object? props, RenderingMode renderingMode, object? globalData, ContainerOptions? container)
    {
        if (container is null)
            return reactService.RenderToStringAsync(componentName, props, renderingMode, globalData);

        if (reactService is IReactContainerRenderer containerRenderer)
            return containerRenderer.RenderToStringAsync(componentName, props, renderingMode, globalData, container);

        throw new NotSupportedException(
            $"{reactService.GetType().Name} does not implement {nameof(IReactContainerRenderer)}, " +
            $"so {nameof(ContainerOptions)} cannot be applied.");
    }
    
#if NET48
    public static IHtmlString React<T>(this HtmlHelper _, string componentName, T props, object? globalData = null, ContainerOptions? container = null)
    {
        var reactService = DependencyResolver.Current.GetService<IReactService>();
        var renderedComponent = RenderToStringAsync(reactService, componentName, props, RenderingMode.ClientAndServer, globalData: globalData, container: container)
            .GetAwaiter().GetResult();

        return new HtmlString(renderedComponent);
    }

    public static IHtmlString React<TComponent>(this HtmlHelper _, TComponent component, object? globalData = null, ContainerOptions? container = null)
        where TComponent : IReactComponent
    {
        var reactService = DependencyResolver.Current.GetService<IReactService>();
        var renderedComponent = RenderToStringAsync(reactService, component.Path, null, component.RenderingMode, globalData, container)
            .GetAwaiter().GetResult();

        return new HtmlString(renderedComponent);
    }

    public static IHtmlString React<TComponent, TProps>(this HtmlHelper _, TComponent component,
        object? globalData = null, ContainerOptions? container = null)
        where TComponent : IReactComponent<TProps> where TProps : IReactComponentProps
    {
        var reactService = DependencyResolver.Current.GetService<IReactService>();
        var renderedComponent = RenderToStringAsync(reactService, component.Path, component.Props, component.RenderingMode, globalData, container).GetAwaiter()
            .GetResult();

        return new HtmlString(renderedComponent);
    }
    
    public static IHtmlString React<T>(this HtmlHelper htmlHelper, string componentName, T props, object? globalData)
        => React(htmlHelper, componentName, props, globalData, null);

    public static IHtmlString React<TComponent>(this HtmlHelper htmlHelper, TComponent component, object? globalData)
        where TComponent : IReactComponent
        => React(htmlHelper, component, globalData, null);

    public static IHtmlString React<TComponent, TProps>(this HtmlHelper htmlHelper, TComponent component, object? globalData)
        where TComponent : IReactComponent<TProps> where TProps : IReactComponentProps
        => React<TComponent, TProps>(htmlHelper, component, globalData, null);

    public static IHtmlString InitJavascript(this HtmlHelper _)
    {
        var reactService = DependencyResolver.Current.GetService<IReactService>();

        return new HtmlString(reactService.GetInitJavascript());
    }
}
#endif

#if NET6_0_OR_GREATER
    public static async Task<IHtmlContent> ReactAsync<T>(this IHtmlHelper htmlHelper, string componentName, T props,
        object? globalData = null, ContainerOptions? container = null)
    {
        var reactService = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IReactService>();

        return new HtmlString(
            await RenderToStringAsync(reactService, componentName, props, RenderingMode.ClientAndServer, globalData: globalData, container: container));
    }

    public static async Task<IHtmlContent> ReactAsync<TComponent>(this IHtmlHelper htmlHelper, TComponent component,
        object? globalData = null, ContainerOptions? container = null)
        where TComponent : IReactComponent
    {
        var reactService = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IReactService>();

        return new HtmlString(
            await RenderToStringAsync(reactService, component.Path, null, component.RenderingMode, globalData, container));
    }

    public static async Task<IHtmlContent> ReactAsync<TComponent, TProps>(this IHtmlHelper htmlHelper,
        TComponent component, object? globalData = null, ContainerOptions? container = null)
        where TComponent : IReactComponent<TProps> where TProps : IReactComponentProps
    {
        var reactService = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IReactService>();

        return new HtmlString(
            await RenderToStringAsync(reactService, component.Path, component.Props, component.RenderingMode,
                globalData, container));
    }

    public static Task<IHtmlContent> ReactAsync<T>(this IHtmlHelper htmlHelper, string componentName, T props, object? globalData)
        => ReactAsync(htmlHelper, componentName, props, globalData, null);

    public static Task<IHtmlContent> ReactAsync<TComponent>(this IHtmlHelper htmlHelper, TComponent component, object? globalData)
        where TComponent : IReactComponent
        => ReactAsync(htmlHelper, component, globalData, null);

    public static Task<IHtmlContent> ReactAsync<TComponent, TProps>(this IHtmlHelper htmlHelper, TComponent component, object? globalData)
        where TComponent : IReactComponent<TProps> where TProps : IReactComponentProps
        => ReactAsync<TComponent, TProps>(htmlHelper, component, globalData, null);

    public static IHtmlContent InitJavascript(this IHtmlHelper htmlHelper)
    {
        var reactService = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IReactService>();

        return new HtmlString(reactService.GetInitJavascript());
    }
}
#endif
