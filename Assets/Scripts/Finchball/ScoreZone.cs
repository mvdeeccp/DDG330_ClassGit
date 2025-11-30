using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    [SerializeField] private int _zoneScore = 10;

    private readonly List<Ball> _ballsInZone = new List<Ball>();

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddBall(Ball ball)
    {
        if (!_ballsInZone.Contains(ball))
        {
            _ballsInZone.Add(ball);
            GameManager.Instance.AddScore(_zoneScore);
        }
    }

    public void RemoveBall(Ball ball)
    {
        if (_ballsInZone.Contains(ball))
        {
            _ballsInZone.Remove(ball);
            GameManager.Instance.AddScore(-_zoneScore);
        }
    }
}
