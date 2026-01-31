using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Spawner : MonoBehaviour
{
    public Transform _startLine;
    public Transform _spawnPoint;
    public Transform _deadLine,_leftWall, _rightWall, _pefick;
    public Transform _catsDroppingTransfrom;
    public Transform _mousePositionLimit;
    public GameManager _gameManager;
    bool _isSpawned, _onTouch;
    float _spawnDelayTime = 0.5f;
    float _droppingCatSpriteSize;
    public GameObject[] _catsPrefabs;
    GameObject _droppingCat;
    int _catsIndexGenerator, _catRandomLvl, _catNextRandomLvl;
    public GameObject _mergeParticleEffect;
    public Image _nextCatIcon;

    void Start()
    {
        _catRandomLvl = CatRandrom();
        SpawnCat();
        _gameManager = FindFirstObjectByType<GameManager>();

        float cameraHeight = Camera.main.orthographicSize * 2;
        float cameraWidth = cameraHeight * Screen.width / Screen.height; 
        _leftWall.position = new Vector3(-cameraWidth / 2, _leftWall.position.y);
        _rightWall.position = new Vector3(cameraWidth / 2, _leftWall.position.y);

        _pefick.transform.localScale = Vector3.one * cameraWidth * 0.22f;
    }


    void Update()
    {
        if (_isSpawned && !_gameManager._gameOver)
        {
            if (Input.GetMouseButton(0)) {
                Vector3 _mouseScreenPos = Input.mousePosition;
                Vector3 _mouseWorldPos = Camera.main.ScreenToWorldPoint(_mouseScreenPos);
                _spawnPoint.position = new Vector3(Mathf.Clamp(_mouseWorldPos.x, _mousePositionLimit.position.x + _droppingCatSpriteSize, -_mousePositionLimit.position.x - _droppingCatSpriteSize), _startLine.position.y ); // расчетать лимит отностительно размера объекта
            }

            if (Input.GetMouseButtonUp(0))
            {
                DropObject();
                _catRandomLvl = _catNextRandomLvl;
            }
        }
    }

    int CatRandrom()
    {
        int _catRandomLvl = 0;
        int randomGroup = Random.Range(0, 100);

        if (randomGroup < 10) // по мере очка увеличивать
        {
            //group 1
            _catRandomLvl = 4;
        }
        else if (randomGroup < 40)
        {
            //group 2
            _catRandomLvl = 3;
        }
        else
        {
            _catRandomLvl = Random.Range(0, 2);
        }
        return _catRandomLvl;
    }

    void DropObject()
    {
        _isSpawned = false;
        _spawnPoint.gameObject.SetActive(false);
        StartCoroutine(SpawnerDelay());
        _droppingCat.transform.parent = _catsDroppingTransfrom;
        _droppingCat.GetComponent<Rigidbody2D>().gravityScale = 1;
        _droppingCat.GetComponent<Cat>().onDrop();
   
    }

    void SpawnCat()
    {
        _spawnPoint.gameObject.SetActive(true);
        _isSpawned = true;
        
        _spawnPoint.position = new Vector3(0, _startLine.position.y );

        _catNextRandomLvl = CatRandrom();
        _nextCatIcon.sprite = _catsPrefabs[_catNextRandomLvl].GetComponent<Cat>()._defaulteIcon;
        _nextCatIcon.GetComponent<Animation>().Play();

        _droppingCat = Instantiate(_catsPrefabs[_catRandomLvl], _spawnPoint);
        _droppingCatSpriteSize = _droppingCat.GetComponent<CapsuleCollider2D>().size.x * _droppingCat.transform.localScale.x / 2;

        _catsIndexGenerator++;
        _droppingCat.GetComponent<Cat>()._isSpawner = true;
        _droppingCat.GetComponent<Cat>()._index = _catsIndexGenerator;
        _droppingCat.GetComponent<Rigidbody2D>().gravityScale = 0;
        
    }

    IEnumerator SpawnerDelay ()
    {
        yield return new WaitForSeconds(_spawnDelayTime);
        SpawnCat();
    }
}
