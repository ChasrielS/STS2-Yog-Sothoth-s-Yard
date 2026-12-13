using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace YogSothothsYard.Scripts;

// One binding per combat visual. A restored or recreated player can already be in chef form.
public partial class LingWardrobe : Node
{
    private Creature? _owner;
    private Node2D? _gesture;

    public override void _Ready()
    {
        var visuals = GetParent();
        if (visuals.GetParent() is not NCreature actor || actor.Entity.Player?.Character is not HaaLouLing ||
            visuals.GetNodeOrNull<Node2D>("Visuals/Gesture") is not { } gesture) return;
        _gesture = gesture;
        _owner = actor.Entity;
        _owner.PowerApplied += OnPowerChanged;
        _owner.PowerRemoved += OnPowerChanged;
        Sync();
    }

    private void OnPowerChanged(PowerModel power)
    {
        if (power is not DaChuXingTaiPower || _owner == null) return;
        Sync();
        if (_owner.IsAlive && _owner.HasPower<DaChuXingTaiPower>())
            LingEffect.Show(_owner, LingCue.Chef);
    }

    private void Sync()
    {
        if (_owner != null && IsInstanceValid(_gesture))
            _gesture!.Call("set_chef", _owner.HasPower<DaChuXingTaiPower>());
    }

    public override void _ExitTree()
    {
        if (_owner != null)
        {
            _owner.PowerApplied -= OnPowerChanged;
            _owner.PowerRemoved -= OnPowerChanged;
        }
        _owner = null;
        _gesture = null;
        RequestReady();
    }
}
