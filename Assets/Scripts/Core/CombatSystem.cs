using UnityEngine;

public class CombatSystem
{
    private CapturedZone _p1Zone;
    private CapturedZone _p2Zone;

    public CombatSystem(CapturedZone p1, CapturedZone p2)
    {
        _p1Zone = p1;
        _p2Zone = p2;
    }

    public CombatResult Resolve(UnitСontroller attacker, UnitСontroller defender)
    {
        if (attacker == null || defender == null)
            return CombatResult.None;

        bool attackerWins = CanCapture(attacker, defender);
        bool defenderWins = CanCapture(defender, attacker);

        PlayerType attackerOwner = attacker.Owner;
        PlayerType defenderOwner = defender.Owner;

        // 🔥 attacker has priority on equal strength
        if (attackerWins || attackerWins == defenderWins)
        {
            Capture(defender, attackerOwner);
            return CombatResult.AttackerWins;
        }
        else
        {
            Capture(attacker, defenderOwner);
            return CombatResult.DefenderWins;
        }
    }

    private void Capture(UnitСontroller unit, PlayerType captor)
    {
        if (unit == null) return;

        CapturedZone zone = captor == PlayerType.Player1 ? _p1Zone : _p2Zone;
        zone.AddCapturedUnit(unit);

        Debug.Log($"[CAPTURE] {unit.Type} -> {captor}");
    }

    private bool CanCapture(UnitСontroller attacker, UnitСontroller target)
    {
        if (attacker == null || target == null)
            return false;

        // 🐭 Mouse vs 🐘 Elephant rule
        if (attacker.Type == UnitType.Mouse && target.Type == UnitType.Elephant)
            return true;

        if (target.Type == UnitType.Mouse && attacker.Type == UnitType.Elephant)
            return false;

        return attacker.Level >= target.Level;
    }
}

public enum CombatResult
{
    None,
    AttackerWins,
    DefenderWins
}