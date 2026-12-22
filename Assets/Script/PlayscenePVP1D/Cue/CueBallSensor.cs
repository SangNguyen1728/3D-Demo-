using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CueBallSensor : MonoBehaviour
{
    private CueStickController controller;
    void Start() { controller = GameServices.CueStickController; }

    private void OnCollisionEnter(Collision collision)
    {
        controller = GameServices.CueStickController;
    }
}
