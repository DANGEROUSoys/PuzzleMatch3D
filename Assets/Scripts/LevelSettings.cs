using System;
using UnityEngine;

public class LevelSettings : MonoBehaviour
{

    private ObjectPlaceController _objectPlaceController;
    private MatchPool _matchPool;

    [SerializeField] private ObjectPlaceController.GameModes _levelGameMode;
    [SerializeField] private int _maxMatchesInPool;

    [ContextMenu("SetLevelSettings")] private void SetLevelSettings()
    {
        _objectPlaceController = FindObjectOfType<ObjectPlaceController>();
        _matchPool = FindObjectOfType<MatchPool>();

        _objectPlaceController.ChangeLevelGameMode(_levelGameMode);
        _matchPool.SetMaxObjectsInPool(_maxMatchesInPool);
        _matchPool.SetCurrentMatchesInPool();
        _matchPool.ShowMatchPool(_levelGameMode);
    }
}
