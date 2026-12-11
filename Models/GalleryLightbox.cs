using Microsoft.AspNetCore.Components;

namespace FitClothing.Components.Common;

public partial class GalleryLightbox
{
    [Parameter]
    public List<string> Images { get; set; } = [];

    [Parameter]
    public int CurrentIndex { get; set; }

    [Parameter]
    public bool IsOpen { get; set; }

    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    [Parameter]
    public EventCallback<int> CurrentIndexChanged { get; set; }

    private async Task Close()
    {
        IsOpen = false;

        await IsOpenChanged.InvokeAsync(false);
    }

    private async Task Next()
    {
        CurrentIndex =
            (CurrentIndex + 1) % Images.Count;

        await CurrentIndexChanged
            .InvokeAsync(CurrentIndex);
    }

    private async Task Previous()
    {
        CurrentIndex =
            (CurrentIndex - 1 + Images.Count)
            % Images.Count;

        await CurrentIndexChanged
            .InvokeAsync(CurrentIndex);
    }
}