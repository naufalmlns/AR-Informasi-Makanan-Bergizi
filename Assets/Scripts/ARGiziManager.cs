using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using UnityEngine.SceneManagement; // <--- [DITAMBAHKAN] Wajib untuk berpindah Scene

public class ARGiziManager : MonoBehaviour {

    public static ARGiziManager instance; 

    [Header("UI Components Utama")]
    public GameObject panelInfoGizi;   
    public Image imageInfoGizi;        
    public GameObject tombolBukaInfo;  
    
    [Header("UI Scanner (Layar AR)")]
    public GameObject uiScannerArea;   
    public GameObject teksArahkanKamera; 

    [Header("Panel Nama Makanan (Layar AR)")]
    public GameObject panelNamaMakanan;  
    public TextMeshProUGUI teksNamaMakanan; 

    [Header("Database Gizi")]
    public Sprite[] daftarGambarGizi;  
    public string[] daftarNamaMakanan; 

    private int markerAktifID = -1;    

    void Awake() {
        instance = this; 
        
        // Reset state awal UI
        if(panelInfoGizi != null) panelInfoGizi.SetActive(false); 
        if(tombolBukaInfo != null) tombolBukaInfo.SetActive(false); 
        if(panelNamaMakanan != null) panelNamaMakanan.SetActive(false); 
        
        if(uiScannerArea != null) uiScannerArea.SetActive(true); 
        if(teksArahkanKamera != null) teksArahkanKamera.SetActive(true); 
    }

    void Update() {
        // <--- [BARU] LOGIKA TOMBOL BACK ANDROID --->
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Jika Panel Gizi sedang terbuka, tombol Back hanya akan menutup panel
            if (panelInfoGizi != null && panelInfoGizi.activeInHierarchy)
            {
                TutupPanelInfoGizi();
            }
            // Jika Panel Gizi tertutup (layar sedang mode kamera), tombol Back akan keluar ke Main Menu
            else
            {
                // PENTING: Pastikan nama Scene ini sama persis dengan yang ada di Build Settings
                SceneManager.LoadScene("MainMenu"); 
            }
        }
    }

    // --- FUNGSI 1: Marker Ditemukan ---
    public void SetMarkerAktif(int idMarker) {
        if (markerAktifID != -1 || (panelInfoGizi != null && panelInfoGizi.activeInHierarchy)) {
            return; 
        }

        markerAktifID = idMarker; 
        
        if (panelInfoGizi != null && !panelInfoGizi.activeInHierarchy) {
            if(tombolBukaInfo != null) tombolBukaInfo.SetActive(true);

            if (idMarker >= 0 && idMarker < daftarNamaMakanan.Length) {
                if (teksNamaMakanan != null) teksNamaMakanan.text = daftarNamaMakanan[idMarker];
            }
            if (panelNamaMakanan != null) panelNamaMakanan.SetActive(true);
            if (teksArahkanKamera != null) teksArahkanKamera.SetActive(false);
        }
    }

    // --- FUNGSI 2: Marker Hilang ---
    public void HapusMarkerAktif() {
        markerAktifID = -1; 
        
        if(tombolBukaInfo != null) tombolBukaInfo.SetActive(false);
        
        if (panelInfoGizi != null && !panelInfoGizi.activeInHierarchy) {
            if (panelNamaMakanan != null) panelNamaMakanan.SetActive(false);
            if (teksArahkanKamera != null) teksArahkanKamera.SetActive(true);
        }
    }

    // --- FUNGSI 3: Tombol "Informasi Gizi" Diklik ---
    public void BukaPanelInfoGizi() {
        if (markerAktifID != -1 && markerAktifID < daftarGambarGizi.Length) {
            
            imageInfoGizi.sprite = daftarGambarGizi[markerAktifID];
            panelInfoGizi.SetActive(true);
            
            if(tombolBukaInfo != null) tombolBukaInfo.SetActive(false);
            if(uiScannerArea != null) uiScannerArea.SetActive(false);
            
        } else {
            Debug.LogError("Tidak ada marker yang terscan atau ID salah!");
        }
    }

    // --- FUNGSI 4: Tombol "Close/X" di Panel Info Diklik ---
    public void TutupPanelInfoGizi() {
        if(panelInfoGizi != null) panelInfoGizi.SetActive(false);
        if(uiScannerArea != null) uiScannerArea.SetActive(true);
        
        if (markerAktifID != -1) {
            if(tombolBukaInfo != null) tombolBukaInfo.SetActive(true);
            if(panelNamaMakanan != null) panelNamaMakanan.SetActive(true);
            if(teksArahkanKamera != null) teksArahkanKamera.SetActive(false);
        } else {
            if(panelNamaMakanan != null) panelNamaMakanan.SetActive(false);
            if(teksArahkanKamera != null) teksArahkanKamera.SetActive(true);
        }
    }
}