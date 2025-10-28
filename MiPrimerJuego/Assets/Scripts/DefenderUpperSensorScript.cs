using System;
using UnityEngine;

public class DefenderUpperSensorScript : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 9)
        {
            GameEvents.AddPoints(1);
        }
    }
}
