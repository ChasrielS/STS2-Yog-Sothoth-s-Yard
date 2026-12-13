using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class WeiJiaRenChuDao : HaaLouLingCard
{
    public WeiJiaRenChuDao() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllAllies) { }
    protected override bool UsesKnife => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Amount", 4)];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var limit = DynamicVars["Amount"].IntValue;
        var spent = await SpendKnife(context, Math.Min(Knife, limit));
        await LingEffect.Gesture(Owner, "Sweep", 0f);
        LingEffect.Show(Owner.Creature, LingCue.FamilySweep, spent, behind: true);
        var turns = limit - spent;
        if (turns > 0) await Apply<WuFaHuoDeDaoShiPower>(context, turns);
        foreach (var player in CombatState!.Players.Where(player => player.Creature.IsAlive))
        {
            await PowerCmd.Apply<MianYiPower>(context, player.Creature, 1, Owner.Creature, this);
            if (player.Creature.HasPower<MianYiPower>()) LingEffect.Hold(player.Creature, LingCue.FamilyGuard);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Amount"].UpgradeValueBy(-1);
    }
}
