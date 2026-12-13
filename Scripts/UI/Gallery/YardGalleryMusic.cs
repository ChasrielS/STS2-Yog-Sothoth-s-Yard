using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.Blitz;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.Dread;
using STS2RitsuLib.Audio;
using STS2RitsuLib.Scaffolding.Godot.NodeAttachments;
using YogSothothsYard.Scripts.Shadow;

namespace YogSothothsYard.Scripts;

// The menu caches its screens. A gallery can stay in the tree long after
// the player has gone back, and a random pick can add a second background.
public partial class YardGalleryMusic : Node
{
    private Control? _backgrounds;
    private bool _pending;
    private bool _active;
    private static int _visibleGalleries;
    private static bool _mutedHere;

    internal static void Register()
    {
        var registry = ModNodeAttachmentRegistry.For(Entry.ModId);
        registry.RegisterReadyChild<NCharacterSelectScreen, YardGalleryMusic>("gallery_music", static _ => new());
        registry.RegisterReadyChild<NBlitzScreen, YardGalleryMusic>("blitz_gallery_music", static _ => new());
        registry.RegisterReadyChild<NDreadScreen, YardGalleryMusic>("dread_gallery_music", static _ => new());
        registry.RegisterReadyChild<NMultiplayerLoadGameScreen, YardGalleryMusic>("load_gallery_music", static _ => new());
    }

    public override void _EnterTree()
    {
        _backgrounds = GetParent().GetNodeOrNull<Control>("AnimatedBg")
            ?? GetParent().GetNodeOrNull<Control>("%AnimatedBg");
        if (_backgrounds == null) return;
        _backgrounds.VisibilityChanged += ScheduleRefresh;
        _backgrounds.ChildOrderChanged += ScheduleRefresh;
        ScheduleRefresh();
    }

    // Coalesce removal and insertion on the same frame, including switches
    // between two Yard characters. Changing paintings never interrupts music.
    private void ScheduleRefresh()
    {
        if (_pending) return;
        _pending = true;
        Callable.From(Refresh).CallDeferred();
    }

    private void Refresh()
    {
        _pending = false;
        if (!IsInsideTree() || _backgrounds == null) return;
        var top = _backgrounds.IsVisibleInTree() && _backgrounds.GetChildCount() > 0
            ? _backgrounds.GetChild(-1).SceneFilePath : null;
        SetActive(!string.IsNullOrEmpty(top) && ModelDb.AllCharacters.Any(character =>
            ShadowRun.IsYardCharacter(character) && character.CharacterSelectBg == top));
    }

    private void SetActive(bool active)
    {
        if (_active == active) return;
        _active = active;
        const string music = FmodStudioRouting.MusicBus;
        if (active)
        {
            if (++_visibleGalleries != 1) return;
            var bus = FmodStudioBusAccess.TryGetBus(music);
            // Leave an existing mute intact. The music slider, SFX and
            // ambience stay live, and the menu track continues in time.
            _mutedHere = bus != null && bus.HasMethod("get_mute") && !bus.Call("get_mute").AsBool()
                && FmodStudioBusAccess.TrySetMute(music, true);
        }
        else if (--_visibleGalleries == 0 && _mutedHere)
        {
            FmodStudioBusAccess.TrySetMute(music, false);
            _mutedHere = false;
        }
    }

    public override void _ExitTree()
    {
        if (IsInstanceValid(_backgrounds))
        {
            _backgrounds!.VisibilityChanged -= ScheduleRefresh;
            _backgrounds.ChildOrderChanged -= ScheduleRefresh;
        }
        _backgrounds = null;
        SetActive(false);
    }
}
