using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using static System.MathF;

namespace YogSothothsYard.Scripts;

internal enum LingCue
{
    Strike, Windup, HeavyCut, LowSlice, Sweep, Julienne, Mince, TemperedCut, Ignite, RisingCut, SpiritCut,
    BrokenMirror, MirrorEcho, ShadeRend, GhostDraw, TautCord, CurseKnot, Cycle, Finale, Splash,
    Release, Sever, Refraction, Refrain, Unbind, Oblivion, Breath, Talisman, Purify, Gather,
    Ripple, Soul, Mirror, Wraith, Vigor, Reward, Riposte, Entrust, Share,
    FamilySweep, FamilyGuard, CounterGuard, Deflect, Block, SteelBind, SteelBurst, Sheathe, Forms,
    KnifeWork, StoveFire, Steam, Chop, Spices, Feast, Recipe, Exchange, Debt,
    FortuneDish, FortuneKnife, FortuneEnergy,
    Chef,
    Hunt, HotSteel, Breach, Borrow, CrossCut, Flourish, WokToss, Surge,
    Parry, Footing, ProtectBook, ProtectStove, Sash, Undertow, Focus, Carve, Stone, Balance, BalanceSpark, Practice,
    Burden, Cleanse, CastOff, HexWall, Lure, Chest, Twin, Origin, HexBlock, PullCard, Keep, DoubleSoul,
    Ancient, Forage, Market, Shopping, Restock, Uncanny, Baskets, Refill, Change,
    Hearth, Cookware, Busy, QuickDish, Menu, Plating, Plenty, Table, Helpings, Kindle, Stoking, Burner,
    Constellation, Octet, Claypot, Brine, RedBroth, Lotus, Depth, Pearls, Hotpot, Cuttlefish, Sear,
    Skewers, Vermicelli, Congee, ChiliOil, PoisonSteam, Scorch, HotSplash, FallingStar, BrineWake, PearlScale,
    Piquant, PetalWind, StuffedTofu
}

public partial class LingEffect : Node2D
{
    internal const string PropsPath = "res://images/vfx/haa_lou_ling/yan_xi.png";
    internal const string SpiritsPath = "res://images/vfx/haa_lou_ling/shou_ling.png";
    internal const string PantryPath = "res://images/vfx/haa_lou_ling/shi_cai.png";

    private LingCue _cue;
    private Creature? _target;
    private Vector2? _anchor;
    private Vector2 _source;
    private float _age, _pulse, _duration = .52f, _radius = 115f, _floor = 102f, _speed = 1f;
    private int _level, _stroke;
    private Texture2D? _props, _spirits, _pantry;
    private Texture2D? _picture;

    internal static Vector2? Center(Creature creature) => creature.GetCreatureNode()?.VfxSpawnPosition;

    // TriggerAnim only plays character audio for the built-in Attack, Cast and PowerUp triggers.
    internal static Task Gesture(Player player, string trigger, float delay)
    {
        bool sweep = trigger == "Sweep";
        bool power = trigger == "Apron";
        var actor = player.Creature;
        if (player.Character is not HaaLouLing character)
            return CreatureCmd.TriggerAnim(actor, sweep ? "Attack" : power ? "PowerUp" : "Cast", delay);
        if (actor.IsAlive && actor.GetCreatureNode() != null)
            SfxCmd.Play(sweep ? character.AttackSfx : power ? character.PowerUpSfx : character.CastSfx);
        return CreatureCmd.TriggerAnim(actor, trigger, delay);
    }

    internal static Vector2? Hand(Creature creature)
    {
        var node = creature.GetCreatureNode();
        if (node == null) return null;
        return node.Visuals.GetNodeOrNull<Node2D>("Visuals/Gesture") is { } wrist && wrist.HasMethod("hand_position")
            ? wrist.Call("hand_position").AsVector2() : node.VfxSpawnPosition;
    }

    private static LingEffect? Create(Creature target, LingCue cue, int level = 0, int stroke = 0, float delay = 0)
    {
        if (target.GetCreatureNode() is not { } node) return null;
        var floor = Abs(node.GlobalPosition.Y - node.VfxSpawnPosition.Y);
        return new LingEffect
        {
            _cue = cue,
            _anchor = node.VfxSpawnPosition,
            _target = target,
            _age = -delay,
            _duration = Lifetime(cue),
            _level = Math.Clamp(level, 0, 100),
            _stroke = stroke,
            _radius = Math.Clamp(node.Visuals.Bounds.Size.X * Abs(node.Visuals.GlobalScale.X) * .46f, 85f, 204f),
            _floor = Math.Clamp(floor, 45f, 240f)
        };
    }

    private static float Lifetime(LingCue cue) => cue switch
    {
        LingCue.Strike or LingCue.Julienne or LingCue.Mince or LingCue.LowSlice => .46f,
        LingCue.Cycle or LingCue.MirrorEcho or LingCue.CurseKnot => .56f,
        LingCue.FamilyGuard or LingCue.CounterGuard => float.PositiveInfinity,
        LingCue.FamilySweep => 1.44f,
        LingCue.Recipe or LingCue.Exchange or LingCue.Feast or LingCue.Forms => 1.45f,
        LingCue.Windup => .65f,
        LingCue.Steam or LingCue.StoveFire or LingCue.Debt or LingCue.Chop or LingCue.KnifeWork => 1.2f,
        LingCue.Finale or LingCue.ShadeRend or LingCue.Oblivion or LingCue.Breath => 1.04f,
        LingCue.Ignite or LingCue.Sweep or LingCue.TautCord => .68f,
        LingCue.Purify or LingCue.Sever => .63f,
        LingCue.Talisman => 1.04f,
        LingCue.Chef => 1.14f,
        LingCue.Breach or LingCue.CrossCut or LingCue.HotSteel => .59f,
        LingCue.Hunt or LingCue.Borrow or LingCue.Flourish or LingCue.Surge => .76f,
        LingCue.WokToss => .94f,
        LingCue.Parry or LingCue.BalanceSpark => .63f,
        LingCue.Balance or LingCue.Practice or LingCue.Stone or LingCue.Carve => 1.16f,
        LingCue.Sash or LingCue.Undertow or LingCue.ProtectStove => .98f,
        LingCue.Burden or LingCue.Cleanse or LingCue.CastOff => .96f,
        LingCue.HexWall or LingCue.Lure or LingCue.Chest or LingCue.Twin or LingCue.Origin => 1.24f,
        LingCue.HexBlock or LingCue.PullCard or LingCue.Keep or LingCue.DoubleSoul => .67f,
        LingCue.Ancient or LingCue.Forage or LingCue.Market or LingCue.Shopping or LingCue.Uncanny or
            LingCue.Baskets or LingCue.Change => 1.45f,
        LingCue.Hearth or LingCue.Cookware or LingCue.Plenty or LingCue.Table => 1.32f,
        LingCue.Busy or LingCue.QuickDish or LingCue.Menu or LingCue.Plating or LingCue.Kindle => 1.15f,
        LingCue.Constellation or LingCue.Lotus or LingCue.Cuttlefish or LingCue.Hotpot => 1.55f,
        LingCue.Octet or LingCue.Claypot or LingCue.Brine or LingCue.RedBroth or LingCue.Depth or
            LingCue.Pearls or LingCue.Sear => 1.21f,
        LingCue.Skewers or LingCue.Vermicelli or LingCue.Congee or LingCue.ChiliOil or LingCue.PoisonSteam or
            LingCue.Scorch or LingCue.HotSplash or LingCue.FallingStar or LingCue.BrineWake or LingCue.PearlScale or
            LingCue.Piquant or LingCue.PetalWind => .68f,
        _ => .87f
    };

    // AttackCommand owns the hit node and attaches it to the same container as a native hit.
    internal static LingEffect? Hit(Creature target, LingCue cue, int level = 0, int stroke = 0)
    {
        // In Instant mode several damage callbacks can run during the same frame.
        // Preserve the attacks and their numbers, but draw one accent for each target.
        if (SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant &&
            cue is LingCue.Strike or LingCue.Julienne or LingCue.Mince or LingCue.CurseKnot or LingCue.Cycle
                or LingCue.CrossCut or LingCue.Breach &&
            target.GetVfxContainer() is { } layer)
        {
            foreach (var node in layer.GetChildren())
                if (node is LingEffect other && other._target == target && other._cue == cue && other._age == 0 &&
                    !other.IsQueuedForDeletion())
                {
                    if (cue is LingCue.CrossCut or LingCue.Breach) other._stroke = stroke;
                    return null;
                }
        }
        return Create(target, cue, level, stroke);
    }

    internal static LingEffect? Show(Creature target, LingCue cue, int level = 0, float delay = 0, bool behind = false)
    {
        var parent = behind ? target.GetBackVfxContainer() : target.GetVfxContainer();
        if (parent == null || Create(target, cue, level, delay: delay) is not { } effect) return null;
        parent.AddChildSafely(effect);
        return effect;
    }

    // Several callbacks can resolve at once. Reuse the live accent for this recipient
    // and restart its short flourish without delaying or combining combat events.
    internal static void Pulse(Creature owner, LingCue cue)
    {
        if (owner.GetVfxContainer() is not { } parent) return;
        foreach (var child in parent.GetChildren())
        {
            if (child is not LingEffect fx || fx._target != owner || fx._cue != cue || fx.IsQueuedForDeletion()) continue;
            fx._level = Math.Min(3, fx._level + 1);
            fx._pulse = fx._age;
            fx._duration = fx._age + Lifetime(cue);
            return;
        }
        Show(owner, cue, 1);
    }

    public override void _Ready()
    {
        if (_anchor is { } point) GlobalPosition = point;
        // Position personal effects beside the actor even when the encounter faces left.
        if ((_target?.Player != null && _cue is >= LingCue.Parry and <= LingCue.StuffedTofu) ||
            _cue is LingCue.Chef or LingCue.KnifeWork or LingCue.StoveFire or LingCue.Steam or LingCue.Chop or
            LingCue.Spices or LingCue.Feast or LingCue.Recipe or LingCue.Exchange or LingCue.Debt or
            LingCue.FortuneDish or LingCue.FortuneEnergy or LingCue.FortuneKnife or LingCue.Forms or
            LingCue.Ignite or LingCue.Sheathe or LingCue.FamilySweep or LingCue.CounterGuard or LingCue.FamilyGuard or LingCue.TautCord)
            FaceWithOwner();
        if (NCombatRoom.Instance != null) NCombatVfxVisibility.Attach(this);
        _speed = SaveManager.Instance.PrefsSave.FastMode switch
        {
            FastModeType.Fast => 1.32f,
            FastModeType.Instant => 1.8f,
            _ => 1f
        };
    }
    private void FaceWithOwner()
    {
        if (_target?.GetCreatureNode()?.Visuals.GetNodeOrNull<Node2D>("Visuals") is not { } body) return;
        float side = body.GlobalTransform.X.X < 0 ? -1f : 1f;
        if (System.Math.Sign(Transform.X.X) != side) Transform = new Transform2D(new Vector2(side, 0), Vector2.Down, Position);
    }

    public override void _Process(double delta)
    {
        _age += (float)delta * (float.IsPositiveInfinity(_duration) ? 1f : _speed);
        if (float.IsPositiveInfinity(_duration)) { FaceWithOwner(); UpdateWard(); }
        if (_age >= _duration) { QueueFree(); return; }
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_age < 0 || _age >= _duration) return;
        try
        {
            switch (_cue)
            {
                case LingCue.Strike or LingCue.Windup or LingCue.HeavyCut or LingCue.LowSlice or LingCue.Sweep or
                    LingCue.Julienne or LingCue.Mince or LingCue.TemperedCut or LingCue.Ignite or
                    LingCue.RisingCut or LingCue.SpiritCut or LingCue.BrokenMirror or LingCue.MirrorEcho or
                    LingCue.ShadeRend or LingCue.GhostDraw or LingCue.TautCord or LingCue.CurseKnot or
                    LingCue.Cycle or LingCue.Finale or LingCue.Splash:
                    PaintCut(_age);
                    break;
                case LingCue.Release or LingCue.Sever or LingCue.Refraction or LingCue.Refrain or
                    LingCue.Unbind or LingCue.Oblivion or LingCue.Breath or LingCue.Talisman or
                    LingCue.Purify or LingCue.Gather:
                    PaintSpirit(_age);
                    break;
                case LingCue.Ripple or LingCue.Soul or LingCue.Mirror or LingCue.Wraith or
                    LingCue.Vigor or LingCue.Reward or LingCue.Riposte or LingCue.Entrust or LingCue.Share:
                    PaintFlight(_age);
                    break;
                case LingCue.FamilySweep or LingCue.FamilyGuard or LingCue.CounterGuard or
                    LingCue.Deflect or LingCue.Block or LingCue.SteelBind or LingCue.SteelBurst or
                    LingCue.Sheathe or LingCue.Forms:
                    PaintWard(_age);
                    break;
                case LingCue.Chef:
                    PaintChef(_age);
                    break;
                case LingCue.Hunt or LingCue.HotSteel or LingCue.Breach or LingCue.Borrow or LingCue.CrossCut or
                    LingCue.Flourish or LingCue.WokToss or LingCue.Surge:
                    PaintEdge(_age);
                    break;
                case LingCue.Parry or LingCue.Footing or LingCue.ProtectBook or LingCue.ProtectStove or
                    LingCue.Sash or LingCue.Undertow or LingCue.Focus or LingCue.Carve or LingCue.Stone or
                    LingCue.Balance or LingCue.BalanceSpark or LingCue.Practice:
                    PaintStance(_age);
                    break;
                case LingCue.Burden or LingCue.Cleanse or LingCue.CastOff or LingCue.HexWall or LingCue.Lure or
                    LingCue.Chest or LingCue.Twin or LingCue.Origin or LingCue.HexBlock or LingCue.PullCard or
                    LingCue.Keep or LingCue.DoubleSoul:
                    PaintSeal(_age);
                    break;
                case LingCue.Ancient or LingCue.Forage or LingCue.Market or LingCue.Shopping or LingCue.Restock or
                    LingCue.Uncanny or LingCue.Baskets or LingCue.Refill or LingCue.Change:
                    PaintMarket(_age);
                    break;
                case LingCue.Hearth or LingCue.Cookware or LingCue.Busy or LingCue.QuickDish or LingCue.Menu or
                    LingCue.Plating or LingCue.Plenty or LingCue.Table or LingCue.Helpings or LingCue.Kindle or
                    LingCue.Stoking or LingCue.Burner:
                    PaintBanquet(_age);
                    break;
                case LingCue.Constellation or LingCue.Octet or LingCue.Claypot or LingCue.Brine or LingCue.RedBroth or
                    LingCue.Lotus or LingCue.Depth or LingCue.Pearls or LingCue.Hotpot or LingCue.Cuttlefish or LingCue.Sear:
                    PaintDelicacy(_age);
                    break;
                case LingCue.Skewers or LingCue.Vermicelli or LingCue.Congee or LingCue.ChiliOil or LingCue.PoisonSteam or
                    LingCue.Scorch or LingCue.HotSplash or LingCue.FallingStar or LingCue.BrineWake or LingCue.PearlScale or
                    LingCue.Piquant or LingCue.PetalWind or LingCue.StuffedTofu:
                    PaintAftertaste(_age - _pulse);
                    break;
                default:
                    PaintKitchen(_age);
                    break;
            }
            Flush();
        }
        finally { ReleaseBuffer(); }
    }

    private enum Part
    {
        Lid, Basket, Wok, Fan, Harvest, Board, Cleaver, Ledger, Rice, Curse, Seal, Mirror, Spices,
        Coin, Scroll, Blossom, Fox, Tail, Cloud, Shade, Knot, Shackle,
        Cookbook, Stove, Hamper, Ladle, Shoot, Cabbage, Pepper, StrangeMeat,
        Bundle, Chest, GuardCard, Apron, Roots, Bamboo, Roast, Shrimp
    }

    // Pixel bounds include the outline and a narrow transparent bleed on each sheet.
    private static readonly Rect2[] Regions =
    [
        new(20,59,281,243), new(325,48,286,265), new(622,73,313,224), new(977,45,253,279),
        new(21,329,290,294), new(314,385,306,222), new(630,421,304,132), new(942,366,310,222),
        new(21,681,277,233), new(358,652,242,272), new(639,656,276,260), new(943,638,302,290),
        new(5,967,306,261), new(334,963,268,265), new(629,979,296,248), new(950,977,280,237),
        new(3,0,520,516), new(526,6,487,511), new(1014,126,517,278),
        new(0,527,513,457), new(548,518,434,502), new(995,563,541,421),
        new(44,35,239,269), new(335,51,274,245), new(648,33,270,271), new(966,36,262,272),
        new(70,341,204,269), new(337,331,271,278), new(652,342,258,245), new(961,354,269,233),
        new(36,638,254,282), new(341,639,263,277), new(651,641,244,279), new(932,630,312,295),
        new(20,945,291,302), new(331,972,262,251), new(636,962,269,255), new(929,974,316,243)
    ];

    private void Prop(Part part, Vector2 p, float width, float a = 1, float angle = 0, float vertical = 1,
        Color? tint = null, Vector2? pivot = null)
    {
        var tex = part >= Part.Cookbook ? _pantry ??= GD.Load<Texture2D>(PantryPath)
            : part < Part.Fox ? _props ??= GD.Load<Texture2D>(PropsPath)
            : _spirits ??= GD.Load<Texture2D>(SpiritsPath);
        var rect = Regions[(int)part];
        Stamp(tex, rect, p, width, a, angle, vertical, tint, pivot);
    }
    private void Stamp(Texture2D? tex, Rect2 rect, Vector2 p, float width, float a, float angle = 0,
        float vertical = 1, Color? tint = null, Vector2? pivot = null)
    {
        if (tex == null || Abs(width) < .1f || a < .003f) return;
        Flush();
        var size = rect.Size * (Abs(width) / rect.Size.X);
        DrawSetTransform(p, angle, new Vector2(Sign(width), vertical));
        DrawTextureRectRegion(tex, new Rect2(-size * (pivot ?? new Vector2(.5f, .5f)), size), rect, Fade(tint ?? White, a));
        DrawSetTransform(O);
    }
}
