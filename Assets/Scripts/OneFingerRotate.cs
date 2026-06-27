using UnityEngine;

public class OneFingerRotator : MonoBehaviour
{
    [Header("Kecepatan Putar")]
    public float speed = 0.2f;

    void Update()
    {
        // SYARAT MUTLAK: Hanya jalan jika jari yang nempel CUMA SATU
        // Kalau jari ada 2 (saat mau twist), script ini akan diam (mati suri)
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                // LOGIKA 1: Geser Kiri-Kanan (Horizontal)
                // Memutar objek pada sumbu Y (Global) agar bisa lihat samping
                // Tanda minus (-) agar arah putarannya natural mengikuti jari
                transform.Rotate(0, -touch.deltaPosition.x * speed, 0, Space.World);

                // LOGIKA 2: Geser Atas-Bawah (Vertikal)
                // Memutar objek pada sumbu X (Camera relative) agar bisa lihat bawah/atas
                // Kita pakai Space.World di sini agar rotasinya tetap tegak lurus layar
                transform.Rotate(touch.deltaPosition.y * speed, 0, 0, Space.World);
            }
        }
    }
}