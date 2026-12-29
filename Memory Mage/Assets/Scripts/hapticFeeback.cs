using UnityEngine;
using CandyCoded.HapticFeedback;

public class hapticFeeback : MonoBehaviour
{
    public void ShortVibration()
    {
        HapticFeedback.LightFeedback();
    }

    public void LongVibration()
    {
        HapticFeedback.HeavyFeedback();
    }
}
