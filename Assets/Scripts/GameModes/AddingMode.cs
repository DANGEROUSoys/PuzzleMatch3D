using UnityEngine;

[CreateAssetMenu]
public class AddingMode : GameMode
{
    public override void Action(PlaceForObject currentPlace, MatchPool matchPool)
    {
        switch (currentPlace.CurrentState)
        {
            case PlaceForObject.PlaceStates.Empty: // Если пусто и не оригинал

                if(matchPool.CurrentMatchInPool > 0) // И есть спички в пуле
                {
                    currentPlace.SetState(PlaceForObject.PlaceStates.NotOriginalMatch); // Заменить состояние на "Есть спичка, НЕ оригинал"
                    matchPool.DecreaseCount(); // Удалить 1 спичку из пула
                }
                break;
            case PlaceForObject.PlaceStates.OriginalEmpty: //Если пусто и оригинал
                break;
            case PlaceForObject.PlaceStates.IsMatch: //Если пусто и оригинал
                break;
            case PlaceForObject.PlaceStates.NotOriginalMatch:
                if(!currentPlace.IsOriginal) // Если не оригинал
                {
                    currentPlace.SetState(PlaceForObject.PlaceStates.Empty); // Заменить состояние на "Пусто"
                    matchPool.IncreaseCount();
                }
                else return;
                break;

            default:
                break;
        }
    }
}
