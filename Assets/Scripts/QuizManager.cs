using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject detailTopik;     // Panel Quiz (Sedang main)
    public GameObject panelListTopik;  // Panel Menu Utama
    
    public GameObject panelResult;     // Panel Hasil Akhir
    public TextMeshProUGUI textSkor;   // Text untuk menampilkan "Skor : 90"

    [Header("UI Quiz Elements")]
    public TextMeshProUGUI textPertanyaan;
    public TextMeshProUGUI textIndikator;
    public TextMeshProUGUI[] textTombolJawaban;

    public Button[] tombolJawaban;

    public Button btnNext;
    public Button btnBack;
    public Button btnSubmit; 

    [Header("Data")]
    public DataTopik[] semuaTopik;

    private List<DataSoal> soalAktifSesiIni = new List<DataSoal>();
    
    // [MODIFIKASI] Hapus "= new int[4]" agar array bisa menyesuaikan jumlah soal nanti
    private int[] jawabanSesiIni; 

    private int indexTopikAktif;
    private int indexSoalAktif;

    [Header("Settings Warna")]
    private Color colorBase;
    private Color colorSelected;

    void Awake()
    {
        if (!ColorUtility.TryParseHtmlString("#FFB972FF", out colorBase)) colorBase = Color.white;
        if (!ColorUtility.TryParseHtmlString("#AD6F30FF", out colorSelected)) colorSelected = Color.gray;
        
        if (panelResult != null) panelResult.SetActive(false); 
    }

    public void BukaTopik(int indexTopik)
    {
        indexTopikAktif = indexTopik;
        indexSoalAktif = 0;

        SiapkanDanAcakSoal();

        // [MODIFIKASI] Buat ukuran array jawaban sama persis dengan jumlah soal yang ada
        jawabanSesiIni = new int[soalAktifSesiIni.Count];
        for (int i = 0; i < jawabanSesiIni.Length; i++) 
        {
            jawabanSesiIni[i] = -1;
        }

        if (panelListTopik != null) panelListTopik.SetActive(false);
        if (panelResult != null) panelResult.SetActive(false); 
        
        detailTopik.SetActive(true);
        
        if(btnSubmit != null) btnSubmit.gameObject.SetActive(false);
        
        TampilkanSoal();
    }

    void SiapkanDanAcakSoal()
    {
        soalAktifSesiIni.Clear();
        soalAktifSesiIni.AddRange(semuaTopik[indexTopikAktif].listSoal);

        for (int i = 0; i < soalAktifSesiIni.Count; i++)
        {
            DataSoal temp = soalAktifSesiIni[i];
            int randomIndex = Random.Range(i, soalAktifSesiIni.Count);
            soalAktifSesiIni[i] = soalAktifSesiIni[randomIndex];
            soalAktifSesiIni[randomIndex] = temp;
        }
    }

    void TampilkanSoal()
    {
        DataSoal data = soalAktifSesiIni[indexSoalAktif];

        textPertanyaan.text = data.pertanyaan;
        
        // [MODIFIKASI] Indikator teks berubah menjadi dinamis (Contoh: "Soal 1 Dari 15")
        textIndikator.text = "Soal " + (indexSoalAktif + 1) + " Dari " + soalAktifSesiIni.Count;

        for (int i = 0; i < 4; i++)
        {
            textTombolJawaban[i].text = data.pilihanJawaban[i];
            tombolJawaban[i].GetComponent<Image>().color = colorBase; 
        }

        int jawabanTersimpan = jawabanSesiIni[indexSoalAktif];
        if (jawabanTersimpan != -1)
        {
            tombolJawaban[jawabanTersimpan].GetComponent<Image>().color = colorSelected;
        }

        btnBack.interactable = (indexSoalAktif > 0);

        // [MODIFIKASI] Cek apakah index soal saat ini adalah soal terakhir
        if (indexSoalAktif == soalAktifSesiIni.Count - 1) 
        {
            btnNext.interactable = false; 
            if(btnSubmit != null) btnSubmit.gameObject.SetActive(true); 
        }
        else 
        {
            btnNext.interactable = true; 
            if(btnSubmit != null) btnSubmit.gameObject.SetActive(false); 
        }
    }

    public void Jawab(int indexPilihan)
    {
        jawabanSesiIni[indexSoalAktif] = indexPilihan;
        TampilkanSoal();
    }

    public void OnClickNext()
    {
        // [MODIFIKASI] Tombol next hanya berfungsi jika belum mencapai soal terakhir
        if (indexSoalAktif < soalAktifSesiIni.Count - 1) 
        {
            indexSoalAktif++;
            TampilkanSoal();
        }
    }

    public void OnClickBack()
    {
        if (indexSoalAktif > 0)
        {
            indexSoalAktif--;
            TampilkanSoal();
        }
    }

    public void OnClickSubmit()
    {
        detailTopik.SetActive(false);

        if (panelResult != null) panelResult.SetActive(true); 

        HitungDanTampilkanSkorUI(); 
    }

    void HitungDanTampilkanSkorUI()
    {
        int jumlahBenar = 0;
        
        // [MODIFIKASI] Total soal untuk pembagi skor disesuaikan dengan jumlah soal aktif
        int totalSoal = soalAktifSesiIni.Count;

        for (int i = 0; i < totalSoal; i++)
        {
            int jawabanSiUser = jawabanSesiIni[i];
            int kunciJawabanAsli = soalAktifSesiIni[i].kunciJawaban;

            if (jawabanSiUser == kunciJawabanAsli) jumlahBenar++;
        }

        float nilaiAkhir = ((float)jumlahBenar / totalSoal) * 100;

        if (textSkor != null)
        {
            textSkor.text = "Skor : " + nilaiAkhir.ToString("0"); // "0" untuk membulatkan angka jika ada desimal
        }
        
        Debug.Log($"HASIL QUIZ: {nilaiAkhir}");
    }
    
    public void TutupResultKeMenu()
    {
        if (panelResult != null) panelResult.SetActive(false);
        if (panelListTopik != null) panelListTopik.SetActive(true);
    }

    public void KeluarKeMenu()
    {
        panelResult.SetActive(false);
        if(panelListTopik != null) panelListTopik.SetActive(true);
    }
}