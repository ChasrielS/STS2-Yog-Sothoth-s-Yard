using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class YuBo : HaaLouLingCard
{
    public YuBo() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new IntVar("Ratio", 100)];
    protected override bool UsesGuiYuan => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var amount = (int)decimal.Floor(HaaLouLingCombatRules.GuiYuan(play.Target) * (DynamicVars["Ratio"].IntValue / 100m));
        var origin = LingEffect.Center(play.Target!);
        await Attack(context, play, hitVfx: target =>
        {
            origin = LingEffect.Center(target);
            return LingEffect.Hit(target, LingCue.Splash);
        });
        var others = CombatState!.HittableEnemies.Where(target => target != play.Target).ToList();
        var previous = others.Select(HaaLouLingCombatRules.GuiYuan).ToArray();
        await HaaLouLingCombatRules.GiveGuiYuanGroup(context, others.Select(target => (target, amount)), Owner.Creature, this);
        for (int i = 0; i < others.Count; i++)
            if (HaaLouLingCombatRules.GuiYuan(others[i]) > previous[i])
                LingEffect.Send(origin, others[i], LingCue.Ripple, i);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1); AddKeyword(CardKeyword.Retain);
    }
}
