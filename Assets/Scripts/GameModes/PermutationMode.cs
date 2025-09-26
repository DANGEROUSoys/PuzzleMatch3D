using UnityEngine;

[CreateAssetMenu]
public class PermutationMode : GameMode
{
    public override void Action(PlaceForObject currentPlace, MatchPool matchPool)
    {
        switch (currentPlace.CurrentState)
        {
            case PlaceForObject.PlaceStates.Empty: // Если пусто и не оригинал

                if(matchPool.CurrentMatchInPool > 0) // И есть спички в пуле
                {
                    currentPlace.SetState(PlaceForObject.PlaceStates.NotOriginalMatch); // Заменить состояние на "Есть спичка"
                    matchPool.IncreaseAmountChosenMatches();
                    matchPool.DecreaseCount(); // Удалить 1 спичку из пула
                }
                break;

            case PlaceForObject.PlaceStates.OriginalEmpty: //Если пусто и оригинал
                if(matchPool.CurrentMatchInPool > 0) // И есть спички в пуле
                {
                    currentPlace.SetState(PlaceForObject.PlaceStates.IsMatch); // Заменить состояние на "Есть спичка"
                    matchPool.DecreaseCount(); // Удалить 1 спичку из пула
                }
                break;

            case PlaceForObject.PlaceStates.IsMatch:
                if(matchPool.CurrentMatchInPool < matchPool.MaxMatchesInPool && matchPool.AmountChosenMatches < matchPool.MaxMatchesInPool && matchPool.AmountChosenMatches + matchPool.CurrentMatchInPool < matchPool.MaxMatchesInPool) // И есть спички в пуле
                {
                    matchPool.IncreaseCount(); // Добавить 1 спичку в пул

                    if(currentPlace.IsOriginal) // Если оригинал
                        currentPlace.SetState(PlaceForObject.PlaceStates.OriginalEmpty); // Заменить состояние на "Пусто, но оригинал"
                    else // Если не оригинал
                    {
                        matchPool.DecreaseAmountChosenMatches();
                        currentPlace.SetState(PlaceForObject.PlaceStates.Empty); // Заменить состояние на "Пусто"
                    }
                }
                break;

            case PlaceForObject.PlaceStates.NotOriginalMatch:
                matchPool.DecreaseAmountChosenMatches();
                matchPool.IncreaseCount();

                currentPlace.SetState(PlaceForObject.PlaceStates.Empty);
                break;
            default:
                break;
        }
    }
}
