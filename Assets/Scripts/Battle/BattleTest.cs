using System.Collections.Generic;
using UnityEngine;

// Test: wypisuje kolejke pierwszej rundy w konsoli
public class BattleTest : MonoBehaviour
{
    void Start()
    {
        // nazwa, zycie, min obrazenia, max obrazenia, szybkosc
        var warrior = new UnitType("Wojownik", 30, 4, 7, 5);
        var archer = new UnitType("Lucznik", 15, 2, 5, 6);
        var rider = new UnitType("Jezdziec", 40, 6, 9, 8);

        var stacks = new List<UnitStack>
        {
            new UnitStack(warrior, 0, 0, 10),
            new UnitStack(archer, 0, 1, 10),
            new UnitStack(rider, 1, 0, 10),
            new UnitStack(archer, 1, 1, 10),
        };

        int coin = Random.Range(0, 2);
        Debug.Log(coin == 0 ? "Orzel: zaczyna gracz 1" : "Reszka: zaczyna gracz 2");

        var battle = new Battle(stacks, coin);
        for (int i = 0; i < stacks.Count; i++)
        {
            var s = battle.Next();
            Debug.Log($"Runda {battle.Round}: gracz {s.Player + 1}, {s.Count} x {s.Type.Name}");
            battle.Finish();
        }
    }
}
