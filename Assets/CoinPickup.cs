using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    private AudioSource audioSource;
    private bool collected = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            audioSource.Play();

            Debug.Log("Монетка собрана!");

            // Уничтожить монетку после проигрывания звука
            Destroy(gameObject, audioSource.clip.length);
        }
    }
}
