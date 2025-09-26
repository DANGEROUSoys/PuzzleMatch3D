using System.ComponentModel;
using System;
using UnityEngine;

public class ObjectPlaceController : MonoBehaviour
{
    public enum GameModes{
        Adding,
        Picking,
        Permutation
    }
    public static Action OnObjectPlaceInteracted;

    [SerializeField] private GameMode[] _gameModes;

    [SerializeField] private GameModes _levelGameMode;
    public GameModes LevelGameMode => _levelGameMode;
    
    [SerializeField] private MatchPool _matchPool;
    private PlayerInput _playerInput;
    private Camera _camera;

    private void OnEnable()
    {
        _playerInput = new PlayerInput();
        _playerInput.InGame.Enable();
    }

    private void Awake()
    {
        _camera = Camera.main;
    }
    private void Update()
    {
        Vector2 rayVector = _playerInput.InGame.MousePosition.ReadValue<Vector2>();
        Ray ray = _camera.ScreenPointToRay(rayVector);
        RaycastHit raycastHit;

        if(Physics.Raycast(ray, out raycastHit))
        {
            PlaceForObject currentPlace = raycastHit.collider.GetComponent<PlaceForObject>();
            if (currentPlace) //Если курсор на месте для спички
            {
                if(_playerInput.InGame.Click.WasPerformedThisFrame()) //Если игрок нажал на место спички
                {
                    _gameModes[(int)_levelGameMode].Action(currentPlace, _matchPool);
                    OnObjectPlaceInteracted?.Invoke();
                }
            }
        }
    }
    private void OnDisable()
    {
        _playerInput.InGame.Disable();
    }
    internal void ChangeLevelGameMode( GameModes gameModeNumber)
    {
        _levelGameMode = gameModeNumber;
    }
}