using UnityEngine;

public class AutoResetTransform : MonoBehaviour
{
    private Quaternion rotasiAwal;
    private Vector3 skalaAwal;
    private Vector3 posisiAwal;

    void Awake()
    {
        // Mencatat posisi, rotasi, dan skala asli saat game baru mulai
        posisiAwal = transform.localPosition;
        rotasiAwal = transform.localRotation;
        skalaAwal = transform.localScale;
    }

    // Fungsi ini OTOMATIS berjalan setiap kali objek ini menghilang / SetActive(false)
    void OnDisable()
    {
        // Kembalikan ke wujud aslinya
        transform.localPosition = posisiAwal;
        transform.localRotation = rotasiAwal;
        transform.localScale = skalaAwal;
        
        // Debug.Log(gameObject.name + " telah ter-reset otomatis!");
    }
}