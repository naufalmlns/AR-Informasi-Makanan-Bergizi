using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine.SceneManagement; // <--- [BARU] Wajib untuk fungsi Back ke Menu

[System.Serializable]
public class ResepKombinasi
{
    public string namaResep;
    public List<int> kombinasiID;
    public Sprite gambarInfoGizi;
    public GameObject object3D;
}

public class ARComboManager : MonoBehaviour
{
    public static ARComboManager instance;

    [Header("UI Components")]
    public GameObject panelInfoGizi;
    public Image imageInfoGizi;
    public GameObject tombolBukaInfo;

    [Header("UI Scanner (Layar AR)")]
    public GameObject uiScannerArea;
    public GameObject teksArahkanKamera;

    [Header("Panel Nama Makanan (Layar AR)")]
    public GameObject panelNamaMakanan;
    public TextMeshProUGUI teksNamaMakanan;

    [Header("Pengaturan Kamera (Floating 3D)")]
    public Transform kameraAR;
    public float jarakDariKamera = 0.5f;
    public float tinggiDariTengah = -0.1f;
    public float kecepatanFollow = 5f; 

    [Header("Database Kombinasi Skenario")]
    public List<ResepKombinasi> daftarResep;

    private List<int> markerTerscan = new List<int>();
    private ResepKombinasi resepAktif = null;

    void Awake()
    {
        instance = this;

        // Reset semua UI ke kondisi Default (Kamera kosong)
        if (panelInfoGizi != null) panelInfoGizi.SetActive(false);
        if (tombolBukaInfo != null) tombolBukaInfo.SetActive(false);
        if (panelNamaMakanan != null) panelNamaMakanan.SetActive(false);

        if (uiScannerArea != null) uiScannerArea.SetActive(true);
        if (teksArahkanKamera != null) teksArahkanKamera.SetActive(true);

        MatikanSemua3D();
    }

    void Update()
    {
        // 3D akan melayang mengikuti kamera secara HALUS (Smooth Lerp)
        if (resepAktif != null && resepAktif.object3D != null && kameraAR != null)
        {
            // 1. Tentukan Titik Tujuan Akhir
            Vector3 posisiTarget = kameraAR.position + (kameraAR.forward * jarakDariKamera) + (kameraAR.up * tinggiDariTengah);
            Quaternion rotasiTarget = kameraAR.rotation;

            // 2. Bergerak Menuju Target Secara Halus
            resepAktif.object3D.transform.position = Vector3.Lerp(resepAktif.object3D.transform.position, posisiTarget, Time.deltaTime * kecepatanFollow);
            resepAktif.object3D.transform.rotation = Quaternion.Slerp(resepAktif.object3D.transform.rotation, rotasiTarget, Time.deltaTime * kecepatanFollow);
        }

        // <--- [BARU] LOGIKA TOMBOL BACK ANDROID --->
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Jika Panel Gizi sedang terbuka, tombol Back hanya menutup panelnya
            if (panelInfoGizi != null && panelInfoGizi.activeInHierarchy)
            {
                TutupPanelInfoGizi();
            }
            // Jika layar sedang di mode kamera, tombol Back kembali ke Menu Utama
            else
            {
                // PENTING: Pastikan nama ini sama dengan nama file Scene menu Anda!
                SceneManager.LoadScene("MainMenu"); 
            }
        }
    }

    public void TambahMarker(int id)
    {
        if (!markerTerscan.Contains(id)) markerTerscan.Add(id);
        if (panelInfoGizi != null && !panelInfoGizi.activeInHierarchy) CekKombinasi();
    }

    public void HapusMarker(int id)
    {
        if (markerTerscan.Contains(id)) markerTerscan.Remove(id);
        if (panelInfoGizi != null && !panelInfoGizi.activeInHierarchy) CekKombinasi();
    }

    void CekKombinasi()
    {
        MatikanSemua3D();
        resepAktif = null;

        // Kembalikan UI ke mode "Mencari Marker"
        if (tombolBukaInfo != null) tombolBukaInfo.SetActive(false);
        if (panelNamaMakanan != null) panelNamaMakanan.SetActive(false);
        if (teksArahkanKamera != null) teksArahkanKamera.SetActive(true);

        if (markerTerscan.Count >= 2) // Berjalan jika ada 2 atau lebih kartu
        {
            foreach (ResepKombinasi resep in daftarResep)
            {
                bool isCocok = (markerTerscan.Count == resep.kombinasiID.Count) && !markerTerscan.Except(resep.kombinasiID).Any();

                if (isCocok)
                {
                    resepAktif = resep;

                    // 1. Munculkan 3D (Posisi diatur otomatis di Update)
                    if (resepAktif.object3D != null)
                    {
                        // Set posisi awal langsung di depan kamera
                        resepAktif.object3D.transform.position = kameraAR.position + (kameraAR.forward * jarakDariKamera) + (kameraAR.up * tinggiDariTengah);
                        resepAktif.object3D.SetActive(true);
                    }

                    // 2. Munculkan UI
                    if (panelNamaMakanan != null) panelNamaMakanan.SetActive(true);
                    if (teksNamaMakanan != null) teksNamaMakanan.text = resepAktif.namaResep;
                    if (teksArahkanKamera != null) teksArahkanKamera.SetActive(false);
                    if (tombolBukaInfo != null) tombolBukaInfo.SetActive(true);

                    break;
                }
            }
        }
    }

    public void BukaPanelInfoGizi()
    {
        if (resepAktif != null)
        {
            if (imageInfoGizi != null && resepAktif.gambarInfoGizi != null)
            {
                imageInfoGizi.sprite = resepAktif.gambarInfoGizi;
            }
            panelInfoGizi.SetActive(true);
            if (tombolBukaInfo != null) tombolBukaInfo.SetActive(false);
            if (uiScannerArea != null) uiScannerArea.SetActive(false);
        }
    }

    public void TutupPanelInfoGizi()
    {
        if (panelInfoGizi != null) panelInfoGizi.SetActive(false);
        if (uiScannerArea != null) uiScannerArea.SetActive(true);
        CekKombinasi();
    }

    void MatikanSemua3D()
    {
        foreach (ResepKombinasi resep in daftarResep)
        {
            if (resep.object3D != null) resep.object3D.SetActive(false);
        }
    }
}