using UnityEngine;

public class ARResetter : MonoBehaviour
{
    // Variabel untuk menyimpan data asli
    private Vector3 defaultPosition;
    private Quaternion defaultRotation;
    private Vector3 defaultScale;

    void Awake()
    {
        // 1. Saat aplikasi nyala, rekam posisi asli objek (relatif terhadap parent/marker)
        defaultPosition = transform.localPosition;
        defaultRotation = transform.localRotation;
        defaultScale = transform.localScale;
    }

    // Fungsi ini akan dipanggil oleh Vuforia saat marker HILANG atau DITEMUKAN
    public void ResetTransform()
    {
        // 2. Kembalikan ke posisi semula
        transform.localPosition = defaultPosition;
        transform.localRotation = defaultRotation;
        transform.localScale = defaultScale; // Ini yang bikin ukurannya balik normal
        
        Debug.Log("Objek telah di-reset ke posisi awal!");
    }
}