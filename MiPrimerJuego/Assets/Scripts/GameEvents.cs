using System;
using UnityEngine;

public class GameEvents
{
    public static Action<int> onPointsEarned;

    public static void AddPoints(int points)
    {
        onPointsEarned?.Invoke(points);
    }

    public static void PlayerDied()
    {

    }
}
