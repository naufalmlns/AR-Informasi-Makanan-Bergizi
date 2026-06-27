using UnityEngine;

[System.Serializable]
public class DataSoal {
    [TextArea] public string pertanyaan;
    public string[] pilihanJawaban; // A, B, C, D
    public int kunciJawaban; 
}

[System.Serializable]
public class DataTopik {
    public string namaTopik;
    public DataSoal[] listSoal; // Dalam 1 topik, ada array soal (isi 4)
}