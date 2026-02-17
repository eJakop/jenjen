using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(NextScnene());   
    }

    IEnumerator NextScnene()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(1);
    }
}
