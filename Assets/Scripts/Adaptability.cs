using UnityEngine;

public class Adaptability : MonoBehaviour
{
    public Transform _leftWall, _rightWall, _box;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float cameraHeight = Camera.main.orthographicSize * 2;
        float cameraWidth = cameraHeight * Screen.width / Screen.height;
        _leftWall.position = new Vector3(-cameraWidth / 2, _leftWall.position.y);
        _rightWall.position = new Vector3(cameraWidth / 2, _leftWall.position.y);

        //_box.transform.localScale = Vector3.one * cameraWidth * 0.25f;
        _box.transform.localScale = new Vector3(cameraWidth * 0.24f, _box.transform.localScale.y);
    }

}
