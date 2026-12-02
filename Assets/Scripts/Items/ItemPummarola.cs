using System;
using UnityEngine;


public class ItemPummarola : PassiveItem
{
    public override float GetRegenerationHealthBonus() => PassiveItemData.RegenerationHealth * Level;
}

