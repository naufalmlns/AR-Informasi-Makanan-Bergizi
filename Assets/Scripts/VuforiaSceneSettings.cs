using UnityEngine;
using Vuforia; // Wajib untuk mengakses API Vuforia

public class VuforiaSceneSettings : MonoBehaviour
{
    [Header("Setting Vuforia Khusus Scene Ini")]
    [Tooltip("Isi 1 untuk Info Gizi, isi 3 untuk Combo")]
    public int maksimalMarkerBisaDiscan = 1;

    void Start()
    {
        // Beritahu Vuforia: "Tolong jalankan fungsi ini saat kamera sudah menyala"
        VuforiaApplication.Instance.OnVuforiaStarted += UpdateVuforiaSetting;
    }

    void UpdateVuforiaSetting()
    {
        // Memaksa Vuforia mengubah Max Simultaneous sesuai input kita
        VuforiaBehaviour.Instance.SetMaximumSimultaneousTrackedImages(maksimalMarkerBisaDiscan);
        
        Debug.Log("Vuforia di Scene ini disetting melihat: " + maksimalMarkerBisaDiscan + " marker.");
    }
}