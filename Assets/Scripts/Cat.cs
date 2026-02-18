using System.Collections;
using UnityEngine;

public class Cat : MonoBehaviour
{
    public Sprite _defaulteIcon;
    public Animator _animator;
    GameManager _gameManager;
    Spawner _spawner;
    public int _index, _catLvl;
    bool _destroy, _isCollisionEnter;
    public Color _mainColor;
    public bool _isSpawner;
   

    void Start()
    {
        _animator = gameObject.GetComponent<Animator>();
        _gameManager = FindFirstObjectByType<GameManager>();
        _spawner = FindFirstObjectByType<Spawner>();

        if (_isSpawner)
        {
            _animator.SetTrigger("idle2");
            GetComponent<PolygonCollider2D>().enabled = false;
            GetComponent<CapsuleCollider2D>().enabled = false;
        }
        else
        {
            _animator.SetTrigger("idle1");
            GetComponent<PolygonCollider2D>().enabled = true;
            GetComponent<CapsuleCollider2D>().enabled = true;
        }
    }


    private void Update()
    {
        if (_gameManager._gameOver)
        {
            _animator.SetTrigger("dead");
        }

        if (!_isSpawner &&  GetComponent<Rigidbody2D>().linearVelocity.y < 0.1f && GetComponent<Rigidbody2D>().linearVelocity.x < 0.1f && _isCollisionEnter)
        {
            if (transform.position.y > _spawner._deadLine.position.y)
            {
                _gameManager.GameOver(true);
            }
        }
    }

    public void onDrop()
    {
        _isSpawner = false;
        _animator.SetTrigger("idle1");
        StartCoroutine(onAnimTriggerIdle2());
        GetComponent<PolygonCollider2D>().enabled = true;
        GetComponent<CapsuleCollider2D>().enabled = true;
    }

    public void onMerge(int _index)
    {
        this._index = _index;
        _isSpawner = false;
        StartCoroutine(onAnimTriggerIdle2());
#if UNITY_ANDROID
        Vibration.Vibrate(50); // Короткая вибрация 50ms
#endif
    }

    IEnumerator onAnimTriggerIdle2()
    {
        yield return new WaitForSeconds(Random.Range(2, 7));
        _animator.SetTrigger("idle2");
        StartCoroutine(onAnimTriggerIdle1());
    }

    IEnumerator onAnimTriggerIdle1()
    {
        yield return new WaitForSeconds(1);
        _animator.SetTrigger("idle1");
        StartCoroutine(onAnimTriggerIdle2());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_destroy) return;
        if(collision != null) {
            _isCollisionEnter = true;
            if (collision.transform.tag == "Cat")
            {
                if (_catLvl >= _spawner._catsPrefabs.Length - 1) return;
                if (collision.transform.GetComponent<Cat>()._catLvl == _catLvl)
                {
                    if (_index < collision.transform.GetComponent<Cat>()._index) return;

                    _destroy = true;
                    Vector3 newSpawnPostion = Vector3.Lerp(transform.position, collision.transform.position, 0.5f);
                    GameObject _newCat = Instantiate(_spawner._catsPrefabs[_catLvl + 1], newSpawnPostion, Quaternion.identity);

                    _newCat.GetComponent<Cat>().onMerge(_index);
                    GameObject _spawnEffect = Instantiate(_spawner._mergeParticleEffect, newSpawnPostion, Quaternion.identity);
                    _spawnEffect.transform.localScale = _newCat.transform.localScale;
                    _spawnEffect.GetComponent<ParticleSystem>().startColor = _newCat.GetComponent<Cat>()._mainColor;
                    _spawner.MergeSound(_catLvl);
                    _gameManager.AddScore(_catLvl);

                    Destroy(collision.gameObject);
                    Destroy(gameObject);
                }
            }
        }
    }

}
