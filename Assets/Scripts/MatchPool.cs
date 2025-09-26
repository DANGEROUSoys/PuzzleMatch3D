using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MatchPool : MonoBehaviour
{
    public enum PlaceStates
    {
        Empty,
        IsMatch,
    }
    [SerializeField] private ObjectPlaceController _objectPlaceController;
    [SerializeField] private List<GameObject> PlaceObjectStates;

    [SerializeField] private int _maxMatchesInPool;
    public int MaxMatchesInPool => _maxMatchesInPool;

    private int _currentMatchesInPool;
    public int CurrentMatchInPool => _currentMatchesInPool;

    private int _amountChosenMatches;
    public int AmountChosenMatches => _amountChosenMatches;

    private PlaceStates _placeStates;
    private GameObject[] _objectsInPool;

    private void OnValidate()
    {
        if(_currentMatchesInPool < 0){
            _currentMatchesInPool = 0;
        }
        if(_currentMatchesInPool > _maxMatchesInPool){
            _currentMatchesInPool = _maxMatchesInPool;
        }
        if(_amountChosenMatches < 0){
            _amountChosenMatches = 0;
        }
    }
    private void OnEnable()
    {
        ObjectPlaceController.OnObjectPlaceInteracted += ChangeObjectsInPool;
    }

    private void Awake()
    {
        _objectsInPool = new GameObject[_maxMatchesInPool];

        SetCurrentMatchesInPool();
    }

    private void OnDisable()
    {
        ObjectPlaceController.OnObjectPlaceInteracted -= ChangeObjectsInPool;
    }

    public void IncreaseCount()
    {
        _currentMatchesInPool += 1;
    }
    public void DecreaseCount()
    {
        _currentMatchesInPool -= 1;
    }

    public void IncreaseAmountChosenMatches()
    {
        _amountChosenMatches += 1;
    }
    public void DecreaseAmountChosenMatches()
    {
        _amountChosenMatches -= 1;
    }

    internal void SetCurrentMatchesInPool(){
        switch (_objectPlaceController.LevelGameMode)
        {
            case ObjectPlaceController.GameModes.Adding:
                _currentMatchesInPool = _maxMatchesInPool;
                break;
            case ObjectPlaceController.GameModes.Picking:
                _currentMatchesInPool = 0;
                break;
            case ObjectPlaceController.GameModes.Permutation:
                _currentMatchesInPool = 0;
                break;
            
            default:
                break;
        }
    }
    internal void ShowMatchPool(ObjectPlaceController.GameModes gameMode)
    {
        ClearAllObjectsInPool();

        switch (gameMode)
        {
            case ObjectPlaceController.GameModes.Adding:

                SpawnObjectsInPool(PlaceStates.IsMatch);
                break;

            case ObjectPlaceController.GameModes.Picking:

                SpawnObjectsInPool(PlaceStates.Empty);
                break;

            case ObjectPlaceController.GameModes.Permutation:

                SpawnObjectsInPool(PlaceStates.Empty);
                break;
            
            default:
                break;
        }
    }
    private void SpawnObjectsInPool(PlaceStates placeStates)
    {
        for (int i = 0; i < _maxMatchesInPool; i++)
        {
            GameObject newInstance = InstantiatePoolObject(i, placeStates);
        }
    }

    private GameObject InstantiatePoolObject(int i, PlaceStates placeStates)
    {
        GameObject newInstance = Instantiate(PlaceObjectStates[(int)placeStates].gameObject, this.gameObject.transform.position + new Vector3((_maxMatchesInPool-1)*(-0.5f),0.5f,0.25f) + new Vector3(i,0,0), Quaternion.Euler(new Vector3(0,-90,0)),this.gameObject.transform);
        _objectsInPool[i] = newInstance;
        return newInstance;
    }

    internal void ChangeObjectsInPool()
    {
        int countMatchesInPool = _currentMatchesInPool;

        ClearAllObjectsInPool();

        for (int i = 0; i < _objectsInPool.Length; i++)
        {
            GameObject newInstance;

            if(countMatchesInPool > 0)
            {
                newInstance = InstantiatePoolObject(i, PlaceStates.IsMatch);
                countMatchesInPool -= 1;
            }
            else
                newInstance = InstantiatePoolObject(i, PlaceStates.Empty);
        }
    }

    internal void SetMaxObjectsInPool(int maxMatchesInPool)
    {
        _maxMatchesInPool = maxMatchesInPool;
        _objectsInPool = new GameObject[_maxMatchesInPool];
    }
    private void ClearAllObjectsInPool()
    {
        while (GetComponentInChildren<InteractableObject>() != null) 
        {
            DestroyImmediate(GetComponentInChildren<InteractableObject>().gameObject);
        }
    }
}
