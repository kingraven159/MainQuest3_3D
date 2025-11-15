using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Monster
{
    public string name;
    public int hp;
}
public class test : MonoBehaviour
{

    private List<Monster> monsters = new List<Monster>();
    private void hpZero()
    {
        var result = monsters
            .Where(p => p.hp <= 0)
            .ToList();             
    }
}
