using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using YogSothothsYard.Scripts.Cooking;

namespace YogSothothsYard.Scripts;

[RegisterCard(typeof(HaaLouLingCardPool))]
public sealed class ZaiLaiYiLan : HaaLouLingCard
{
    public ZaiLaiYiLan() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var nonRare = IsUpgraded || ErosionRank == 3;
        var extraCopies = IsUpgraded && ErosionRank == 3 ? 2 : 1;
        var copies = Entry.FoodPile.GetPile(Owner).Cards
            .Where(card => nonRare ? card.Rarity != CardRarity.Rare : card.Rarity == CardRarity.Common)
            .SelectMany(card => Enumerable.Range(0, extraCopies).Select(_ => card.CreateClone())).ToList();
        await HaaLouLingCookingService.AddGeneratedIngredients(context, Owner, copies,
            cards => LingEffect.Stock(Owner, LingCue.Baskets, cards));
    }
}
