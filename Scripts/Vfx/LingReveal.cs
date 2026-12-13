using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // These four attacks cross the game's central play marker. Retarget the same card node,
    // not the play container. Its normal discard/exhaust tween still starts at the displayed pose.
    internal static void LiftPlayedCard(CardPlay play)
    {
        if (!play.IsFirstInSeries || play.Card is not (ZhanLingGuiYuan or ZhanLingGuiYuanPoWang or
                YuanLingChuQiao or YiDaoLiWei) || play.Player.Character is not HaaLouLing ||
            NCombatRoom.Instance?.Ui is not { } ui ||
            ui.GetCardFromPlayContainer(play.Card) is not { } node || !node.IsVisibleInTree()) return;

        var from = node.Position;
        var scale = node.Scale;
        // Complete the game's container callback before starting the new arc, as for a replayed card.
        if (node.PlayPileTween is { } native && IsInstanceValid(native) && native.IsValid())
            native.FastForwardToCompletion();
        node.Position = from;
        node.Scale = scale;
        var size = ui.PlayContainer.Size;
        var spot = new Vector2(size.X * .5f, size.Y * .225f) - node.Size * .5f;
        if (play.Card is YiDaoLiWei && play.Target != null && Center(play.Target) is { } enemy)
            spot.X += enemy.X >= ui.GetGlobalRect().GetCenter().X ? -84 : 84;
        float time = SaveManager.Instance.PrefsSave.FastMode switch
        {
            FastModeType.Instant => .015f,
            FastModeType.Fast => .1f,
            _ => .215f
        };
        var tween = node.PlayPileTween = node.CreateTween().SetParallel();
        tween.TweenProperty(node, "position", spot, time).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(node, "scale", Vector2.One * .59f, time).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
    }

    // Let the four forms fan out above the action. Native card nodes retain upgrades,
    // erosion, translated text and the game's own flight to the final pile.
    internal static void Reveal(CardModel card, int slot, int count)
    {
        if (!LocalContext.IsMine(card) || card.Pile == null || CombatManager.Instance.IsEnding ||
            NCombatRoom.Instance is not { } room || NCard.Create(card) is not { } node) return;
        var layer = room.CombatVfxContainer;
        layer.AddChildSafely(node);
        var pile = card.Pile.Type;
        node.UpdateVisuals(pile, CardPreviewMode.Normal);
        var center = room.Ui.GetGlobalRect().GetCenter();
        float index = slot - (count - 1) * .5f;
        var position = new Vector2(center.X + index * 207, center.Y * .445f + index * index * 9);
        node.GlobalPosition = position + new Vector2(-index * 77, 134);
        node.Rotation = index * .24f;
        node.Scale = Vector2.Zero;
        var tween = node.CreateTween().SetParallel();
        float delay = .22f + slot * .066f;
        tween.TweenProperty(node, "global_position", position, .36f).SetDelay(delay)
            .SetTrans(Tween.TransitionType.Quart).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(node, "rotation", index * .045f, .29f).SetDelay(delay)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(node, "scale", Vector2.One * .56f, .265f).SetDelay(delay)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.Chain().TweenCallback(Callable.From(() =>
        {
            var fx = NCardFlyVfx.Create(node, card.Pile?.Type ?? pile, true, card.Owner.Character.TrailPath);
            if (fx != null) layer.AddChildSafely(fx);
            else node.QueueFreeSafely();
        })).SetDelay(.74f);
    }
}
