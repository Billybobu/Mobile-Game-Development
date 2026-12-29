using UnityEngine;
using CandyCoded.HapticFeedback;

public class hapticFeedback : MonoBehaviour
{
    public void ShortVibration()
    {
        HapticFeedback.LightFeedback();
        Debug.Log("Short vibration triggered");
    }

    public void LongVibration()
    {
        HapticFeedback.HeavyFeedback();
        Debug.Log("Long vibration triggered");
    }
}
