using System;
using System.Collections.Generic;
using System.Linq;

// Zasady walki bez UI i bez sieci
public class UnitType
{
    public string Name;
    public int Health, MinDamage, MaxDamage, Speed;

    public UnitType(string name, int health, int minDamage, int maxDamage, int speed)
    {
        Name = name;
        Health = health;
        MinDamage = minDamage;
        MaxDamage = maxDamage;
        Speed = speed;
    }
}

public class UnitStack
{
    public UnitType Type;
    public int Player;     // 0 = orzel (gracz 1), 1 = reszka (gracz 2)
    public int Slot;       // 0-6
    public int Count;
    public int TopHealth;  // zycie pierwszej jednostki w oddziale
    public int SlowRounds;
    public bool HasActed, Waiting;

    public UnitStack(UnitType type, int player, int slot, int count)
    {
        Type = type;
        Player = player;
        Slot = slot;
        Count = count;
        TopHealth = type.Health;
    }

    public bool IsAlive => Count > 0;
    public int Speed => SlowRounds > 0 ? Math.Max(1, Type.Speed - 3) : Type.Speed;

    // Kazda zywa jednostka losuje wlasne obrazenia
    public int RollDamage(Random random)
    {
        int total = 0;
        for (int i = 0; i < Count; i++)
            total += random.Next(Type.MinDamage, Type.MaxDamage + 1);
        return total;
    }

    public void TakeDamage(int damage)
    {
        int total = (Count - 1) * Type.Health + TopHealth - damage;
        if (total <= 0)
        {
            Count = 0;
            TopHealth = 0;
            return;
        }
        Count = (total + Type.Health - 1) / Type.Health;
        TopHealth = total - (Count - 1) * Type.Health;
    }
}

public class Battle
{
    public readonly List<UnitStack> Stacks;
    public readonly int FirstPlayer; // wynik rzutu moneta
    public int Round = 1;
    public UnitStack Current;
    int lastPlayer = -1;

    public Battle(List<UnitStack> stacks, int firstPlayer)
    {
        Stacks = stacks;
        FirstPlayer = firstPlayer;
    }

    public bool IsOver =>
        !Stacks.Any(s => s.IsAlive && s.Player == 0) ||
        !Stacks.Any(s => s.IsAlive && s.Player == 1);

    // Wybiera oddzial, ktory teraz ma ture
    public UnitStack Next()
    {
        if (IsOver) return Current = null;

        Current = Pick();
        if (Current == null)
        {
            NewRound();
            Current = Pick();
        }
        lastPlayer = Current.Player;
        return Current;
    }

    // Po ruchu lub ataku
    public void Finish() => Current.HasActed = true;

    // "Czekaj": oddzial zagra pod koniec rundy
    public void Wait() => Current.Waiting = true;

    UnitStack Pick()
    {
        var ready = Stacks.Where(s => s.IsAlive && !s.HasActed).ToList();
        var normal = ready.Where(s => !s.Waiting).ToList();

        // Najpierw najszybsi, czekajacy w odwrotnej kolejnosci.
        // Przy remisie gracze na zmiane, zaczyna zwyciezca rzutu moneta.
        var order = normal.Count > 0
            ? normal.OrderByDescending(s => s.Speed)
            : ready.OrderBy(s => s.Speed);

        return order
            .ThenBy(s => s.Player == lastPlayer ? 1 : 0)
            .ThenBy(s => s.Player == FirstPlayer ? 0 : 1)
            .ThenBy(s => s.Slot)
            .FirstOrDefault();
    }

    void NewRound()
    {
        Round++;
        lastPlayer = -1;
        foreach (var s in Stacks)
        {
            s.HasActed = false;
            s.Waiting = false;
            if (s.SlowRounds > 0) s.SlowRounds--;
        }
    }
}
