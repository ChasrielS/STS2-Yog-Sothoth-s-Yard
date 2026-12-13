using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using YogSothothsYard.Scripts.Cooking;

namespace YogSothothsYard.Scripts;

[RegisterPower]
public sealed class SuanLaSaoZiTiJinPower : DishPower
{
    protected override string IconFileName => "suan_la_sao_zi_ti_jin";
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.ReplayDynamic, new DynamicVar("Times", 1))];
}

[RegisterPower]
public sealed class TingZaiZhouPower : DishPower
{
    protected override string IconFileName => "ting_zai_zhou";

    public override Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants) =>
        side == CombatSide.Player && participants.Contains(Owner) ? PowerCmd.Decrement(this) : Task.CompletedTask;
}

public abstract class TurnStartBlockDishPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];
    protected override bool HasTurnStartEffect => true;

    protected override async Task OnTurnStart(Player player, PlayerChoiceContext choiceContext, ICombatState combatState, int amount)
    {
        await CreatureCmd.GainBlock(Owner, amount, ValueProp.Unpowered, null);
    }
}

[RegisterPower]
public sealed class MingLuShaoLuoPower : TurnStartBlockDishPower
{
    protected override string IconFileName => "ming_lu_shao_luo";
}

[RegisterPower]
public sealed class KaoRuZhuPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];
    protected override string IconFileName => "kao_ru_zhu";
}

[RegisterPower]
public sealed class FenZhengRouPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromCard<QiGuaiDeRou>(), HoverTipFactory.FromPower<PoisonPower>()];
    protected override string IconFileName => "fen_zheng_rou";
}

[RegisterPower]
public sealed class YanJuJiPower : SingleDishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<JiRou>()];
    protected override string IconFileName => "yan_ju_ji";
}

[RegisterPower]
public sealed class ZhangYuNingMengZhiPower : DishPower
{
    protected override string IconFileName => "zhang_yu_ning_meng_zhi";

    protected override bool HasTurnStartEffect => true;

    protected override async Task OnTurnStart(Player player, PlayerChoiceContext choiceContext, ICombatState combatState, int amount)
    {
        await PlayerCmd.GainEnergy(amount, player);
        await CardPileCmd.Draw(choiceContext, amount, player);
    }
}

[RegisterPower]
public sealed class KouShuiJiPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<JiRou>()];
    protected override string IconFileName => "kou_shui_ji";

    protected override bool HasTurnStartEffect => true;

    protected override async Task OnTurnStart(Player player, PlayerChoiceContext choiceContext, ICombatState combatState, int amount)
    {
        var chickenCount = HaaLouLingCookingService.CountIngredients<JiRou>(player);
        if (chickenCount <= 0)
        {
            return;
        }

        Flash();
        await HaaLouLingCookingService.DamageAllEnemies(
            choiceContext,
            player,
            chickenCount * amount, LingCue.ChiliOil
        );
    }
}

[RegisterPower]
public sealed class GongBaoJiDingPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromCard<JiRou>(), HoverTipFactory.Static(StaticHoverTip.Block)];
    protected override string IconFileName => "gong_bao_ji_ding";
}

[RegisterPower]
public sealed class LuoShiFenPower : TurnStartBlockDishPower
{
    protected override string IconFileName => "luo_shi_fen";
}

[RegisterPower]
public sealed class JiDiZhouPower : DishPower
{
    protected override string IconFileName => "ji_di_zhou";
}

[RegisterPower]
public sealed class ShaoLaShuangPinPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];
    protected override string IconFileName => "shao_la_shuang_pin";
}

[RegisterPower]
public sealed class ZhangChaYaPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];
    protected override string IconFileName => "zhang_cha_ya";
}

[RegisterPower]
public sealed class ZhuDuJiPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<JiRou>()];
    protected override string IconFileName => "zhu_du_ji";
}

