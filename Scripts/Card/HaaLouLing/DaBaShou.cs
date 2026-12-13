using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class DaBaShou : HaaLouLingCard
{
    public DaBaShou() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly) { }
    protected override bool UsesKnife => true;
    internal override bool SpendsAllKnife => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Amount", 4)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        base.AdditionalHoverTips.Concat([HoverTipFactory.FromPower<VigorPower>()]);

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var count = await SpendAllKnife(context, play);
        var target = play.Target!;
        var before = target.GetPowerAmount<VigorPower>();
        await PowerCmd.Apply<VigorPower>(context, target, count * DynamicVars["Amount"].IntValue, Owner.Creature, this);
        if (target.GetPowerAmount<VigorPower>() > before)
            LingEffect.Send(LingEffect.Hand(Owner.Creature), target, LingCue.Vigor, count);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Amount"].UpgradeValueBy(2);
    }
}
