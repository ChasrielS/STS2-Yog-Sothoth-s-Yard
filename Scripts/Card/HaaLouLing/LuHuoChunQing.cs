using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using YogSothothsYard.Scripts.Cooking;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class LuHuoChunQing : HaaLouLingCard
{
    public LuHuoChunQing() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CalculationBaseVar(1), new ExtraDamageVar(2),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(static (card, _) => card.Owner?.PlayerCombatState == null
            ? 0 : HaaLouLingCookingService.GetState(card.Owner).IngredientsUsed)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var used = HaaLouLingCookingService.GetState(Owner).IngredientsUsed;
        var heat = Math.Min(10, (int)Math.Sqrt(used * 3d));
        LingEffect.Show(Owner.Creature, LingCue.Ignite, heat);
        await Attack(context, play, calculated: true, hitVfx: target =>
            LingEffect.Hit(target, LingCue.TemperedCut, heat));
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
