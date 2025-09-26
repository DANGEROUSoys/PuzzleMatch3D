using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataOfObjectPlace", menuName = "DataOfObjectPlace")]
public class DataOfObjectPlace : ScriptableObject
{
    public enum PlaceStates //Если есть новое состояние - добавить сюда и в инспекторе добавить объект
    {
        Empty,
        OriginalEmpty,
        IsMatch
    }

    [Header("Объекты состояний")]
    public List<GameObject> PlaceObjectStates = new List<GameObject>();
}
