using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using YogSothothsYard.Scripts.Cooking;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class DuoXian : HaaLouLingCard
{
    public DuoXian() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move), new ExtraDamageVar(1),
        new CalculationBaseVar(0), new CalculationExtraVar(1),
        new CalculatedVar("CalculatedHits").WithMultiplier(static (card, _) => card.Owner?.PlayerCombatState == null
            ? 0 : HaaLouLingCookingService.GetState(card.Owner).IngredientsGainedThisTurn)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var hits = (int)((CalculatedVar)DynamicVars["CalculatedHits"]).Calculate(play.Target);
        var stroke = 0;
        await Attack(context, play, hitVfx: Hit);
        Godot.Node2D? Hit(MegaCrit.Sts2.Core.Entities.Creatures.Creature target) =>
            LingEffect.Hit(target, LingCue.Mince, stroke: stroke++);
        if (hits > 0)
        {
            var extra = DamageCmd.Attack(DynamicVars.ExtraDamage.BaseValue).FromCard(this, play)
                .Targeting(play.Target!).WithHitCount(hits).WithHitVfxNode(Hit);
            LingEffect.StageAttack(extra, this, play.Target, followUp: true);
            await extra.Execute(context);
        }
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(1);
}
