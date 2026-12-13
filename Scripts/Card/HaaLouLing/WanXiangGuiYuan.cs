using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class WanXiangGuiYuan : HaaLouLingCard
{
    public WanXiangGuiYuan() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move), new IntVar("GuiYuan", 7), new IntVar("Amount", 0)];
    protected override bool UsesGuiYuan => true;
    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var count = ResolveEnergyXValue() + DynamicVars["Amount"].IntValue;
        if (count > 0 && Owner.Character is HaaLouLing)
            await CreatureCmd.TriggerAnim(Owner.Creature, "Breathe", 0f);
        // Keep each stack's modifiers, thresholds and hooks. One native status popup is enough
        // for this play. Further successful applications add lights to the orbit.
        var target = play.Target!;
        bool shown = false;
        for (var i = 0; i < count; i++)
        {
            var before = HaaLouLingCombatRules.GuiYuan(target);
            await HaaLouLingCombatRules.GiveGuiYuanPulse(context, target, DynamicVars["GuiYuan"].IntValue,
                Owner.Creature, this, repeat: shown);
            shown |= HaaLouLingCombatRules.GuiYuan(target) > before;
        }

        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
            .Targeting(target).WithHitCount(count);
        LingEffect.StageAttack(attack, this, play.Target);
        var stroke = 0;
        LingEffect? last = null;
        await attack.WithHitVfxNode(enemy =>
        {
            var hit = LingEffect.Hit(enemy, LingCue.Cycle, stroke: ++stroke);
            if (hit != null) last = hit;
            return hit;
        }).Execute(context);
        if (stroke > 1) last?.FinishCycle();
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["GuiYuan"].UpgradeValueBy(2);
        DynamicVars["Amount"].UpgradeValueBy(1);
    }
}
