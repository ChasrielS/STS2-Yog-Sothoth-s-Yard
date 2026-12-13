using Godot;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting : Control
{
    public enum Season { Kitchen, Pond, Flock }

    [Export] public Season Scene { get; set; }
    [Export] public Texture2D Original { get; set; } = null!;
    [Export] public Texture2D? Plate { get; set; }
    [Export] public Shader Weather { get; set; } = null!;

    [Export] public AudioStreamOggVorbis Ambience { get; set; } = null!;
    private AudioStreamPlayer? _sound;
    private float _gain;
    private ShaderMaterial _sky = null!;
    private TextureRect _backdrop = null!;
    private Control? _screen;
    private float _width, _offset, _time;
    private static readonly StringName Moment = "moment", Frame = "frame";
    private static readonly Color White = Colors.White;
    private static readonly StringName Page = "page";
    private ShaderMaterial? _turn;
    private static float Unit(float u) => Math.Clamp(u, 0f, 1f);
    private static float S(float u, float start, float end)
    {
        u = Unit((u - start) / (end - start));
        return u * u * (3 - 2 * u);
    }
    private static float Fraction(float u) => u - Floor(u);
    private static Vector2 V(float x, float y) => new(x, y);
    private static Vector2 Ray(float angle) => V(Cos(angle), Sin(angle));
    private static float Random01(int id)
    {
        uint n = unchecked((uint)(id * 747796405 + 81541));
        n = unchecked(((n >> (int)((n >> 28) + 4)) ^ n) * 277803737u);
        return ((n >> 22) ^ n) / 4294967296f;
    }
    private static Transform2D Tilt(Vector2 pivot, float angle, Vector2 shift = default)
    {
        var tr = new Transform2D(angle, Vector2.Zero);
        tr.Origin = pivot + shift - tr * pivot;
        return tr;
    }

    // Only the CPU-side contours are prepared off the main thread. All resource
    // loading and rendering remain on the Godot thread.
    internal static void Prepare()
    {
        _ = KitchenParts.Cook;
        _ = PondParts.Tie;
        _ = WinterParts.Profile;
    }

    public override void _Ready()
    {
        _screen = this.GetAncestorOfType<NSubmenu>();
        _sky = new ShaderMaterial { Shader = Weather };
        if (Scene == Season.Kitchen) _sky.SetShaderParameter("sprig", Original);
        _backdrop = new TextureRect
        {
            ShowBehindParent = true,
            Texture = Plate ?? Original,
            Material = _sky,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_backdrop);
        Layout();
        Pose(0);
        if (Ambience != null)
        {
            Ambience.Loop = true;
            _sound = new AudioStreamPlayer { Stream = Ambience, VolumeDb = -80, Bus = "Master" };
            AddChild(_sound);
            _sound.Play();
        }
    }

    internal void MixAmbience(float volume, float step)
    {
        if (_sound == null) return;
        _gain = Unit(_gain + step);
        _sound.StreamPaused = !IsVisibleInTree();
        _sound.VolumeLinear = volume * Sin(_gain * PI * .5f);
    }

    internal void Reveal(Shader light, int direction, float progress)
    {
        var page = V(progress, direction);
        _sky.SetShaderParameter(Page, page);
        if (progress < 1)
        {
            if (_turn == null) Material = _turn = new ShaderMaterial { Shader = light };
            _turn.SetShaderParameter(Page, page);
        }
        else if (_turn != null)
        {
            Material = null;
            _turn = null;
        }
    }

    private void Layout()
    {
        Vector2 view = _screen?.Size ?? GetViewportRect().Size;
        if (view.Y < 1 || view.X < 1) return;
        float w = 1080 * view.Aspect();
        var scale = Vector2.One * (view.Y / 1080);
        if (_screen != null)
        {
            // Multiplayer load and Dread put AnimatedBg in a padded SubViewport.
            // Map the visible menu into the gallery's local space across both canvases.
            var menu = GetParent<CanvasItem>().GetScreenTransform().AffineInverse() * _screen.GetScreenTransform();
            Position = menu.Origin;
            scale *= menu.Scale;
        }
        if (Mathf.IsEqualApprox(w, _width) && Scale.IsEqualApprox(scale)) return;
        Scale = scale;
        Size = _backdrop.Size = V(w, 1080);
        _width = w;
        // Align the face with the open side of the character sheet, even on 16:10 and ultrawide.
        float focus = w * Mathf.Lerp(.73f, .659f, S(w, 1350, 1920));
        if (_screen is NMultiplayerLoadGameScreen && _screen.GetNodeOrNull<Control>("RemotePlayerLoadContainer") is { } players)
        {
            // Leave room for the left cheek beside the additional player list.
            float right = players.GetRect().End.X * 1080 / view.Y;
            focus = Max(focus, Min(w * .82f, right + 165));
        }
        _offset = focus - (Scene switch { Season.Kitchen => 851, Season.Pond => 953, _ => 1275 });
        _sky.SetShaderParameter(Frame, V(_width, _offset));
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        Layout();
        Pose(_time + (float)delta);
    }

    private void Pose(float seconds)
    {
        _time = seconds;
        _sky.SetShaderParameter(Moment, _time);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_width == 0) return;
        DrawSetTransform(V(_offset, 0));
        switch (Scene)
        {
            case Season.Kitchen: Kitchen(_time); break;
            case Season.Pond: Pond(_time); break;
            case Season.Flock: Flock(_time); break;
        }
        Flush();
    }
}
