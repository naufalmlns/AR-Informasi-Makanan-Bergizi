using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Lapisan 1: Menu Utama")]
    public GameObject panelMainMenu;

    [Header("Lapisan 2: Panel Sesi")]
    public GameObject panelSesi1;
    public GameObject panelSesi2; 
    // public GameObject panelSesi3; // Siapkan saja dulu

    [Header("Lapisan 3: Panel Kuis")]
    public GameObject panelKuisSesi1;
    // public GameObject panelKuisSesi2;

    void Awake()
    {
        // Pastikan saat aplikasi baru mulai, hanya Menu Utama yang terbuka
        BukaMainMenu();
    }

    void Update()
    {
        // --- LOGIKA TOMBOL BACK ANDROID ---
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 1. Cek dari lapisan terdalam (Panel Kuis)
            if (panelKuisSesi1 != null && panelKuisSesi1.activeInHierarchy)
            {
                // Tutup Kuis, kembali ke Sesi 1
                TutupKuisKeSesi1();
            }
            // 2. Cek lapisan tengah (Panel Sesi 1 atau 2)
            else if (panelSesi1 != null && panelSesi1.activeInHierarchy)
            {
                // Tutup Sesi 1, kembali ke Menu Utama
                BukaMainMenu();
            }
            else if (panelSesi2 != null && panelSesi2.activeInHierarchy)
            {
                BukaMainMenu();
            }
            // 3. Cek lapisan terluar (Menu Utama)
            else if (panelMainMenu != null && panelMainMenu.activeInHierarchy)
            {
                // Jika di Menu Utama menekan Back, berarti user ingin keluar aplikasi
                KeluarAplikasi();
            }
        }
    }

    // --- FUNGSI NAVIGASI UI ---
    // Fungsi-fungsi di bawah ini juga bisa Anda pasangkan ke Event OnClick tombol UI di Canvas!

    public void BukaMainMenu()
    {
        if (panelMainMenu) panelMainMenu.SetActive(true);
        if (panelSesi1) panelSesi1.SetActive(false);
        if (panelSesi2) panelSesi2.SetActive(false);
        if (panelKuisSesi1) panelKuisSesi1.SetActive(false);
    }

    public void BukaSesi1()
    {
        if (panelMainMenu) panelMainMenu.SetActive(false);
        if (panelSesi1) panelSesi1.SetActive(true);
        if (panelKuisSesi1) panelKuisSesi1.SetActive(false);
    }

    public void BukaKuisSesi1()
    {
        if (panelSesi1) panelSesi1.SetActive(false); 
        if (panelKuisSesi1) panelKuisSesi1.SetActive(true);
    }

    public void TutupKuisKeSesi1()
    {
        if (panelKuisSesi1) panelKuisSesi1.SetActive(false);
        if (panelSesi1) panelSesi1.SetActive(true);
    }

    // Fungsi Pindah Scene (Bisa ditaruh di Tombol Play Sesi 1)
    public void PindahKeScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    // Fungsi Keluar Aplikasi
    public void KeluarAplikasi()
    {
        Debug.Log("Keluar dari Aplikasi...");
        Application.Quit();
    }
}