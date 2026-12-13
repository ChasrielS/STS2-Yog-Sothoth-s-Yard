using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class HouJiBoFa : HaaLouLingCard
{
    public HouJiBoFa() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(7),
        new ExtraDamageVar(3),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(static (card, _) => SkillsThisTurn(card))
    ];

    private static int SkillsThisTurn(CardModel card) => card.Owner?.Creature.CombatState is not { } state ? 0 :
        CombatManager.Instance.History.CardPlaysFinished.Count(entry =>
            entry.CardPlay.Player == card.Owner && entry.CardPlay.Card.Type == CardType.Skill && entry.HappenedThisTurn(state));

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int stored = SkillsThisTurn(this);
        await Attack(context, play, calculated: true, hitVfx: enemy => LingEffect.Hit(enemy, LingCue.Surge, stored));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2);
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
}
