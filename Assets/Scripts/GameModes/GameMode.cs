using System;
using UnityEngine;

public abstract class GameMode: ScriptableObject
{
    public abstract void Action(PlaceForObject currentPlace, MatchPool matchPool);
}