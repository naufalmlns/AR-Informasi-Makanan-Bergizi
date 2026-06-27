using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk urusan Scene

public class SceneController : MonoBehaviour
{
    // Fungsi ini untuk memanggil Scene berdasarkan Nama (String)
    public void PindahScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    // Fungsi tambahan: Untuk Keluar dari Aplikasi
    public void KeluarGame()
    {
        Debug.Log("Keluar dari Game..."); // Cek di editor
        Application.Quit();
    }
}