using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class ShouShi : HaaLouLingCard
{
    public ShouShi() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override bool UsesKnife => true;
    internal override bool SpendsAllKnife => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CalculationBaseVar(7), new CalculationExtraVar(5), new CalculatedBlockVar(ValueProp.Move).WithMultiplier(static (card, _) => HaaLouLingCombatRules.KnifeForCard(card))];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var knife = HaaLouLingCombatRules.KnifeForCard(this);
        await SpendAllKnife(context, play);
        LingEffect.Show(Owner.Creature, LingCue.Sheathe, knife);
        await Cmd.CustomScaledWait(.10f, .21f);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(play.Target),
            DynamicVars.CalculatedBlock.Props, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2); DynamicVars.CalculationExtra.UpgradeValueBy(2);
    }
}
