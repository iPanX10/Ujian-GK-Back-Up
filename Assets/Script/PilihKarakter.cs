using UnityEngine;

// Menyimpan karakter yang dipilih di Main Menu (tersimpan di PlayerPrefs)
// dan menentukan nama scene map sesuai karakter tersebut.
public static class PilihKarakter
{
    const string Kunci = "KarakterTerpilih";

    // 1 = karakter 1 (Idle), 2 = karakter 2 (stumble)
    public static int Terpilih
    {
        get { return PlayerPrefs.GetInt(Kunci, 1); }
        set
        {
            PlayerPrefs.SetInt(Kunci, Mathf.Clamp(value, 1, 2));
            PlayerPrefs.Save();
        }
    }

    // Nama yang tampil di UI (ganti di sini kalau mau nama lain)
    public static string Nama(int nomor)
    {
        return nomor == 2 ? "KARAKTER 2" : "KARAKTER 1";
    }

    // map = 1, 2, atau 3
    public static string NamaScene(int map)
    {
        if (Terpilih == 2)
        {
            switch (map)
            {
                case 2:  return "GamePlay 2 Char2";
                case 3:  return "GamePlay 3 Char2";
                default: return "GamePlay Char2";
            }
        }

        switch (map)
        {
            case 2:  return "GamePlay2";
            case 3:  return "GamePlay 3";
            default: return "GamePlay";
        }
    }
}