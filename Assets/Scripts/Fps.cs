using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Fps : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Text;
    float _t;

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void LateUpdate()
    {
        _t -= Time.deltaTime;
        if (_t <= 0) {
            _t = 0.1f;
            Text.text = ((int)(1.0f / Time.deltaTime)).ToString();
        }
     
    }

   
}
