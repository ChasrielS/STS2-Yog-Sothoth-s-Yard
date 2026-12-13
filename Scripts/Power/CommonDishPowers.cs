using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace YogSothothsYard.Scripts;

[RegisterPower]
public sealed class ChangFenPower : DishPower
{
    protected override string IconFileName => "chang_fen";
}

[RegisterPower]
public sealed class ChaoHeFenPower : DishPower
{
    protected override string IconFileName => "chao_he_fen";
}

[RegisterPower]
public sealed class SuShiLengPanPower : DishPower
{
    protected override string IconFileName => "su_shi_leng_pan";
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.ReplayDynamic, new DynamicVar("Times", 1))];
}

[RegisterPower]
public sealed class BoBoJiPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<JiRou>()];
    protected override string IconFileName => "bo_bo_ji";
}

[RegisterPower]
public sealed class XueHuaJiNaoPower : DishPower
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<JiRou>()];
    protected override string IconFileName => "xue_hua_ji_nao";
}

[RegisterPower]
public sealed class MaYiShangShuPower : DishPower
{
    protected override string IconFileName => "ma_yi_shang_shu";
}
