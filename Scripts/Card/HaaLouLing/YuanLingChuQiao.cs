using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using YogSothothsYard.Scripts.Shadow;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class YuanLingChuQiao : HaaLouLingCard
{
    public YuanLingChuQiao() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(27, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HaaLouLingCardChoices.CurseTip(ErosionRank)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        LingEffect.Show(Owner.Creature, LingCue.GhostDraw, behind: true);
        var origin = LingEffect.Center(play.Target!);
        await Attack(context, play, hitVfx: target => LingEffect.Hit(target, LingCue.ShadeRend));
        var strand = 0;
        foreach (var pile in new[] { PileType.Draw, PileType.Hand, PileType.Discard })
        {
            var curse = HaaLouLingCardChoices.CreateCurse(Owner, ShadowRanks.Of(this));
            var result = await CardPileCmd.AddGeneratedCardToCombat(curse, pile, Owner);
            if (!result.success) continue;
            LingEffect.Reveal(result.cardAdded, strand, 3);
            LingEffect.Send(origin, Owner.Creature, LingCue.Wraith, strand++);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(10);
    }
}
