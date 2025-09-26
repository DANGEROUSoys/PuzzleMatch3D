using UnityEngine;
using System.Collections.Generic;


public class PlaceForObject : MonoBehaviour
{
    public enum PlaceStates //Если есть новое состояние - добавить сюда и в инспекторе добавить объект
    {
        Empty,
        OriginalEmpty,
        IsMatch,
        NotOriginalMatch
    }

    [Header("Объекты состояний")]
    public List<GameObject> PlaceObjectStates = new List<GameObject>();

    [Space]

    [SerializeField] private bool _isOriginal;
    public bool IsOriginal => _isOriginal;
    
    [SerializeField] private bool _isLevelSolution;
    public bool IsLevelSolution => _isLevelSolution;

    [SerializeField] private PlaceStates _currentState;
    public PlaceStates CurrentState => _currentState;

    public void HideAllPlaceObjects()
    {
        foreach (var gameObject in PlaceObjectStates)
        {
            gameObject.SetActive(false);
        }
    }

    public void SetState(PlaceStates placeState)
    {
        HideAllPlaceObjects();
        _currentState = placeState;
        PlaceObjectStates[(int)_currentState].gameObject.SetActive(true);
    }
    [ContextMenu("SetState")] public void SetStateInEditMode()
    {
        HideAllPlaceObjects();
        PlaceObjectStates[(int)_currentState].gameObject.SetActive(true);
    }
}
