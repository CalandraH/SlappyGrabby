using Dalamud.Bindings.ImGui;

namespace GrabbySlappy;

/// <summary>The ticks under the sliders of the cum settings.</summary>
internal static class CumTicks {
    internal static bool Draw(Settings config) {
        var changed = UiToggle("Eyes close when hit##cum", ref config.CumEyeClose);
        if(ImGui.IsItemHovered()) PluginTip.Text("Closes an eye when cum lands on or near it.");
        return changed | ResetIcon(config, nameof(Settings.CumEyeClose));
    }
}
