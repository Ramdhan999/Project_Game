using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Variabel buat masukin target (bola)
    public Transform bola; 
    
    // Variabel buat nyimpen jarak awal kamera ke bola
    private Vector3 offset; 

    void Start()
    {
        // Pas game mulai, kita hitung dan simpan jarak antara kamera dan bola
        offset = transform.position - bola.position;
    }

    // Pake LateUpdate biar pergerakan kamera dieksekusi SETELAH bola bergerak, jadi lebih mulus
    void LateUpdate() 
    {
        // Posisi kamera = posisi bola + jarak awal tadi
        transform.position = bola.position + offset;
    }
}