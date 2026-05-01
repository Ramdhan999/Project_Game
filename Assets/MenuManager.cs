using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelTutorial; // Slot buat Panel Tutorial
    public AudioSource audioSource;  // Slot buat Speaker
    public AudioClip sfxKlik;        // Slot buat suara klik

    void Start()
    {
        // Pastikan tutorial mati pas awal
        if(panelTutorial != null) panelTutorial.SetActive(false);
    }

    // Fungsi pas mencet tombol PLAY
    public void MulaiGame()
    {
        MainkanSuaraKlik();
        SceneManager.LoadScene("SceneUtama"); 
    }

    // Fungsi pas mencet CARA BERMAIN
    public void BukaTutorial()
    {
        MainkanSuaraKlik();
        panelTutorial.SetActive(true);
    }

    // Fungsi pas mencet CLOSE di tutorial
    public void TutupTutorial()
    {
        MainkanSuaraKlik();
        panelTutorial.SetActive(false);
    }

    public void KeluarGame()
    {
        MainkanSuaraKlik();
        Debug.Log("Game Keluar!");
        Application.Quit();
    }

    void MainkanSuaraKlik()
    {
        if(audioSource != null && sfxKlik != null)
        {
            audioSource.PlayOneShot(sfxKlik);
        }
    }
}