using UnityEngine;

public class FPSLimiter : MonoBehaviour
{
    void Awake(){
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 144;
    }
}
