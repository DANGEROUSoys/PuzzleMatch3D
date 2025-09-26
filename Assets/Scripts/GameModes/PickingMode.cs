using UnityEngine;

[CreateAssetMenu]
public class PickingMode : GameMode
{
    public override void Action(PlaceForObject currentPlace, MatchPool matchPool)
    {
        switch (currentPlace.CurrentState)
        {
            case PlaceForObject.PlaceStates.Empty:
                break;
            case PlaceForObject.PlaceStates.OriginalEmpty:
                if(matchPool.CurrentMatchInPool > 0) // И есть спички в пуле
                {
                    currentPlace.SetState(PlaceForObject.PlaceStates.IsMatch); // Заменить состояние на "Есть спичка"
                    matchPool.DecreaseCount(); // Удалить 1 спичку из пула
                }
                break;
            case PlaceForObject.PlaceStates.IsMatch:

                if(currentPlace.IsOriginal && matchPool.CurrentMatchInPool < matchPool.MaxMatchesInPool)
                {
                    matchPool.IncreaseCount(); // Если оригинал
                    currentPlace.SetState(PlaceForObject.PlaceStates.OriginalEmpty); // Заменить состояние на "Пусто, но оригинал"
                }
                break;
            case PlaceForObject.PlaceStates.NotOriginalMatch:
                break;
            default:
                break;
        }
    }
}
