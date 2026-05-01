using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BallController : MonoBehaviour
{
    public float speed = 500f;
    private Rigidbody rb;

    public TextMeshProUGUI teksSkor;
    public TextMeshProUGUI teksMenang;
    private int jumlahKoin;
    private bool isBeres = false;

    private AudioSource audioSFX; // Speaker 1: Buat Koin & Menang
    
    // --- TAMBAHAN ---
    public AudioSource audioGelinding; // Speaker 2: Buat suara jalan
    public AudioClip sfxKoin;
    public AudioClip sfxMenang;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSFX = GetComponent<AudioSource>(); 
        
        jumlahKoin = 0;
        SetTeksSkor();
        teksMenang.gameObject.SetActive(false);
    }

    // Pake Update biasa buat ngatur suara biar lebih responsif
    void Update() 
    {
        if (isBeres == true)
        {
            // Kalau udah menang, matiin suara gelinding
            audioGelinding.Stop();
            return;
        }

        // Ngecek kecepatan bola. Kalau lebih dari 1, berarti lagi ngegelinding
        if (rb.linearVelocity.magnitude > 1f) 
        {
            if (!audioGelinding.isPlaying) // Kalau suara belum nyala, nyalain
            {
                audioGelinding.Play();
            }
        }
        else // Kalau bola berhenti / pelan banget
        {
            if (audioGelinding.isPlaying) // Pause suaranya
            {
                audioGelinding.Pause();
            }
        }
    }

    void FixedUpdate()
    {
        if (isBeres == true) return;

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        rb.AddForce(movement * speed * Time.deltaTime);

        if (transform.position.y < -5f)
        {
            RestartLevel();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isBeres == true) return;

        if (other.gameObject.CompareTag("Koin"))
        {
            other.gameObject.SetActive(false);
            jumlahKoin = jumlahKoin + 1;
            SetTeksSkor();
            audioSFX.PlayOneShot(sfxKoin); 
        }
        else if (other.gameObject.CompareTag("Finish"))
        {
            isBeres = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            teksMenang.gameObject.SetActive(true);
            audioSFX.PlayOneShot(sfxMenang); 
        }
    }

    void SetTeksSkor()
    {
        teksSkor.text = "Koin: " + jumlahKoin.ToString();
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}