using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class ZhanLingGuiYuanPoWang : HaaLouLingCard
{
    public ZhanLingGuiYuanPoWang() : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy) { }
    protected override bool UsesKnife => true;
    internal override bool SpendsAllKnife => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CalculationBaseVar(10), new ExtraDamageVar(7),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(static (card, _) => HaaLouLingCombatRules.KnifeForCard(card))];
    protected override bool UsesGuiYuan => true;

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        cardSource == this && props.IsPoweredAttack() && cardPlay?.Target != null && target != null && target != cardPlay.Target ? 0.5m : 1m;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var spent = await SpendAllKnife(context, play);
        var primary = play.Target!;
        var origin = LingEffect.Center(primary);
        var attack = DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play)
            .TargetingAllOpponents(CombatState!)
            .WithHitVfxNode(target =>
            {
                if (target != primary)
                {
                    LingEffect.Send(origin, target, LingCue.Mirror);
                    return LingEffect.Hit(target, LingCue.MirrorEcho, spent);
                }
                return LingEffect.Hit(primary, LingCue.BrokenMirror, spent);
            });
        LingEffect.StageAttack(attack, this, primary);
        await attack.Execute(context);
        var targets = attack.Results.SelectMany(hit => hit).GroupBy(result => result.Receiver)
            .Select(results => (results.Key, (int)results.Sum(result => result.TotalDamage)));
        await HaaLouLingCombatRules.GiveGuiYuanGroup(context, targets, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3);
        DynamicVars.ExtraDamage.UpgradeValueBy(3);
    }
}
