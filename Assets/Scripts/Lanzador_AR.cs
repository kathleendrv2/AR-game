using UnityEngine;
using UnityEngine.InputSystem; // Obligatorio para Unity 6

public class Lanzador_AR : MonoBehaviour
{
    public GameObject bolaPrefab;
    public Transform puntoDisparo;
    public float fuerza = 500f;

    void Update()
    {
        // En Unity 6 usamos Pointer.current para Mouse y Touch
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Disparar();
        }
    }

    void Disparar()
    {
        GameObject nuevaBola = Instantiate(bolaPrefab, puntoDisparo.position, puntoDisparo.rotation);

        Rigidbody rb = nuevaBola.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(puntoDisparo.forward * fuerza);
        }

        // Esto destruye la bola después de 5 segundos para no saturar el juego
        Destroy(nuevaBola, 5f);

        Debug.Log("¡Bola lanzada!");
    }
}