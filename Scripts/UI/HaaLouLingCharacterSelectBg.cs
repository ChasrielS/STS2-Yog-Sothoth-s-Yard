using Godot;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Saves;
using STS2RitsuLib;
using STS2RitsuLib.Data;
using STS2RitsuLib.Utils.Persistence;

namespace YogSothothsYard.Scripts;

public sealed class GalleryPreferences
{
    public int Scene { get; set; }
}

public partial class HaaLouLingCharacterSelectBg : Control
{
    private const string Key = "character_gallery";
    private static ModDataStore Store => RitsuLibFramework.GetDataStore(Entry.ModId);

    [Export] public Godot.Collections.Array<PackedScene> Paintings { get; set; } = [];

    [Export] public Shader TurnLight { get; set; } = null!;
    private int _index;
    private LingPainting _painting = null!;
    private LingPainting? _outgoing;
    private Control? _arrows;
    private Tween? _transition;

    internal static void Register()
    {
        using (RitsuLibFramework.BeginModDataRegistration(Entry.ModId))
            Store.Register<GalleryPreferences>(Key, "character_gallery.json", SaveScope.Profile,
                defaultFactory: static () => new GalleryPreferences(), autoCreateIfMissing: false);
    }

    public override void _Ready()
    {
        int saved = Store.Get<GalleryPreferences>(Key).Scene;
        _index = saved >= 0 && saved < Paintings.Count ? saved : 0;
        _painting = Paintings[_index].Instantiate<LingPainting>();
        AddChild(_painting);

        if (GetParent().GetParent() is not NCharacterSelectScreen screen) return;
        _arrows = new Control { Name = "HaaLouLingSceneArrows", MouseFilter = MouseFilterEnum.Ignore };
        screen.AddChild(_arrows);
        _arrows.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var panel = screen.GetNode<Control>("%AscensionPanel");
        AddArrow(panel, "Left", -1);
        AddArrow(panel, "Right", 1);
    }

    private void AddArrow(Control panel, string side, int step)
    {
        var template = panel.GetNode<TextureRect>($"HBoxContainer/{side}ArrowContainer/{side}Arrow/TextureRect");
        var button = new NGoldArrowButton { Name = $"{side}Arrow", MouseFilter = MouseFilterEnum.Stop };
        var icon = new TextureRect
        {
            Name = "TextureRect",
            Texture = template.Texture,
            Material = (Material)template.Material.Duplicate(),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        button.AddChild(icon);
        _arrows!.AddChild(button);
        icon.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        void Place()
        {
            Vector2 view = _arrows.Size;
            float scale = Mathf.Min(view.X / 1920f, view.Y / 1080f);
            button.Size = new Vector2(182, 200) * scale;
            icon.PivotOffset = button.Size * 0.5f;
            float inset = 96 * scale;
            button.Position = new Vector2(step < 0 ? inset : view.X - inset, view.Y * 0.465f) - button.Size * 0.5f;
        }
        _arrows.Resized += Place;
        Place();
        button.Released += _ => Switch(step);
    }

    private void Switch(int step)
    {
        _transition?.Kill();
        ClearOutgoing();
        _outgoing = _painting;
        _outgoing.Reveal(TurnLight, step, 1);
        _index = Mathf.PosMod(_index + step, Paintings.Count);
        _painting = Paintings[_index].Instantiate<LingPainting>();
        AddChild(_painting);
        _painting.Reveal(TurnLight, step, 0);
        _transition = CreateTween();
        _transition.TweenMethod(Callable.From<float>(u => _painting.Reveal(TurnLight, step, u)), 0f, 1f, .36);
        _transition.TweenCallback(Callable.From(ClearOutgoing));
        Store.Modify<GalleryPreferences>(Key, data => data.Scene = _index);
        Store.Save(Key);
    }

    public override void _Process(double delta)
    {
        // Godot's master bus already follows master volume and the game's
        // background mute. Mirror the ambience slider's quadratic response here.
        float ambience = SaveManager.Instance.SettingsSave.VolumeAmbience;
        float volume = ambience * ambience * .79f;
        float fade = (float)delta / .32f;
        _painting.MixAmbience(volume, fade);
        _outgoing?.MixAmbience(volume, -fade);
    }

    private void ClearOutgoing()
    {
        if (_outgoing == null) return;
        RemoveChild(_outgoing);
        _outgoing.QueueFree();
        _outgoing = null;
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_arrows))
        {
            _arrows!.Hide();
            _arrows.QueueFree();
        }
    }
}
