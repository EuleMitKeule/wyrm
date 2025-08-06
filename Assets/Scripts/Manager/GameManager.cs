using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Texture2D _mouseTexture = default;
    [SerializeField] Vector3 _mouseHotspot = default;

    [SerializeField] GameObject _playerPrefab = default;
    [SerializeField] GameObject _wyrmPrefab = default;

    [SerializeField] List<string> _levels = default;
    [SerializeField] List<string> _menus = default;

    SoundComponent _soundComponent;

    GameObject _playerSpawn;
    GameObject _wyrmSpawn;
    GameObject _wyrmStart;

    GameObject _safeRoomStartObject;
    SaferoomComponent _safeRoomStartComponent;
    GameObject _safeRoomEndObject;
    SaferoomComponent _safeRoomEndComponent;

    GameObject _cameraObject;
    CameraComponent _camera;

    GameObject _playerObject;
    GameObject _wyrmObject;

    PlayerComponent _playerComponent;
    MoveComponent _moveComponent;
    WyrmComponent _wyrmComponent;
    Animator _wyrmAnimator;

    GameObject _pointSave;

    int _curLevel;

    public static bool canLoadNext;


    void Awake()
    {
        DontDestroyOnLoad(this);
        Service.Provide(this);

        Cursor.SetCursor(_mouseTexture, _mouseHotspot, CursorMode.Auto);

        SceneManager.sceneLoaded += OnSceneLoaded;

        _soundComponent = GetComponent<SoundComponent>();

        CheckState();

        LoadScene(_curLevel);
    }

    void CheckState()
    {
        if (File.Exists(Application.persistentDataPath + "/state"))
        {
            _curLevel = int.Parse(File.ReadAllText(Application.persistentDataPath + "/state"));
        }
        else
        {
            File.Create(Application.persistentDataPath + "/state").Dispose();
            File.WriteAllText(Application.persistentDataPath + "/state", "0");
            _curLevel = 0;
        }
    }

    void FixedUpdate()
    {
        if (!canLoadNext) return;
        if (_playerObject == null) return;
        if (_playerObject.transform.position.x >= _pointSave.transform.position.x)
        {
            OnSaveRoom();
        }
    }

    void SaveState()
    {
        if (File.Exists(Application.persistentDataPath + "/state"))
        {
            File.WriteAllText(Application.persistentDataPath + "/state", _curLevel.ToString());
        }
    }

    public void LoadScene(int level)
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene(_levels[level]);
    }

    public void LoadSceneAdditive(int level)
    {
        SceneManager.LoadScene(_menus[level], LoadSceneMode.Additive);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        
        if (scene.buildIndex > 0 && scene.buildIndex < 20)
        {
            _cameraObject = GameObject.Find("Main Camera");
            _camera = _cameraObject.GetComponent<CameraComponent>();

            _camera.CameraState = CameraComponent.CameraMode.Start;

            _safeRoomStartObject = GameObject.Find("map_saferoom_start_door");
            _safeRoomStartComponent = _safeRoomStartObject.GetComponent<SaferoomComponent>();
            _safeRoomEndObject = GameObject.Find("map_saferoom_end_door");
            _safeRoomEndComponent = _safeRoomEndObject.GetComponent<SaferoomComponent>();

            _safeRoomStartComponent.WyrmRoom += OnWyrmTrigger;
            _safeRoomStartComponent.ExitRoom += OnStartExit;
            _safeRoomStartComponent.SaveRoom += OnStartLeave;
            _safeRoomEndComponent.SaveRoom += OnSaveRoom;
            _safeRoomEndComponent.EnterRoom += OnEndEnter;

            _playerSpawn = GameObject.Find("spawn_player");
            _wyrmSpawn = GameObject.Find("spawn_wyrm");
            _wyrmStart = GameObject.Find("start_wyrm");
            _pointSave = GameObject.Find("point_save");

            _playerObject = Instantiate(_playerPrefab, _playerSpawn.transform.position, Quaternion.identity);
            _wyrmObject = Instantiate(_wyrmPrefab, new Vector3(_wyrmStart.transform.position.x, 0f), Quaternion.identity);
            _playerObject.name = "player";
            _wyrmObject.name = "wyrm";
            _wyrmAnimator = _wyrmObject.GetComponentInChildren<Animator>();
            _wyrmComponent = _wyrmObject.GetComponentInChildren<WyrmComponent>();
            _wyrmComponent.CanMove = false;
            _wyrmAnimator.SetTrigger("chase");

            _playerComponent = _playerObject.GetComponent<PlayerComponent>();
            _moveComponent = _playerObject.GetComponent<MoveComponent>();
            _playerComponent.Death += OnDeath;

            _camera.Setup(_playerObject);

            canLoadNext = true;
        }
    }

    void OnStartLeave()
    {
        _safeRoomStartComponent.SaveRoom -= OnStartLeave;
        _safeRoomStartComponent.SetRightDoor(true);
        _camera.CameraState = CameraComponent.CameraMode.Initial;
    }

    void OnStartExit()
    {
        _safeRoomStartComponent.ExitRoom -= OnStartExit;
        _safeRoomStartComponent.SetRightDoor(false);
        _camera.CameraState = CameraComponent.CameraMode.Normal;
    }

    void OnWyrmTrigger()
    {
        _safeRoomStartComponent.WyrmRoom -= OnWyrmTrigger;
        _wyrmComponent.CanMove = true;
        _wyrmObject.GetComponentInChildren<AudioSource>().Play();
    }

    void OnEndEnter()
    {
        Debug.Log("ENTERROOM");
        _safeRoomEndComponent.EnterRoom -= OnEndEnter;
        _safeRoomEndComponent.SetLeftDoor(false);
        _camera.CameraState = CameraComponent.CameraMode.End;
    }

    void OnSaveRoom()
    {
        Debug.Log("SAVEROOM");

        if (!canLoadNext) return;
        canLoadNext = false;

        _safeRoomEndComponent.SaveRoom -= OnSaveRoom;
        _safeRoomEndComponent.EnterRoom -= OnEndEnter;
        _safeRoomStartComponent.ExitRoom -= OnStartExit;
        _safeRoomStartComponent.SaveRoom -= OnStartLeave;
        _safeRoomStartComponent.WyrmRoom -= OnWyrmTrigger;

        if (_curLevel < _levels.Count)
        {
            _curLevel += 1;
            SaveState();
            LoadScene(_curLevel);
        }
        else
        {
            DeleteSave();
            Application.Quit();
        }
    }

    public void OnButtonNew()
    {
        LoadScene(1);
    }

    void OnDeath()
    {
        LoadScene(_curLevel);
    }

    [ContextMenu("DELETE SAVE")]
    public void DeleteSave()
    {
        if (File.Exists(Application.persistentDataPath + "/state")) File.Delete(Application.persistentDataPath + "/state");
    }
}