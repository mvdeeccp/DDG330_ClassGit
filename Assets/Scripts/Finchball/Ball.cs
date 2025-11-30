using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private ScoreZone _currentZone;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        ScoreZone zone = other.GetComponent<ScoreZone>();
        if (zone != null)
        {
            if (_currentZone != null && _currentZone != zone)
                _currentZone.RemoveBall(this);

            _currentZone = zone;
            _currentZone.AddBall(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ScoreZone zone = other.GetComponent<ScoreZone>();
        if (zone != null && _currentZone == zone)
        {
            _currentZone.RemoveBall(this);
            _currentZone = null;
        }
    }
}
