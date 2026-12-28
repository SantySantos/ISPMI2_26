using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private HPSystemComponent playerHealth;
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private float strength = 0.2f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip impactSound;

    private Vector3 startPosition;
    private Coroutine shakeRoutine;

    private void Awake() => startPosition = transform.localPosition;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDamage += HandleDamage;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDamage -= HandleDamage;

        transform.localPosition = startPosition;
    }

    private void HandleDamage(float remainingHP)
    {
        if (audioSource != null && impactSound != null)
        {
            audioSource.volume = AudioManager.AudioInstance.SFXVolume;
            audioSource.PlayOneShot(impactSound);
        }

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float time = 0f;

        while (time < duration)
        {
            float fade = 1f - time / duration;
            Vector2 offset = Random.insideUnitCircle * (strength * fade);
            transform.localPosition = startPosition + (Vector3)offset;

            time += Time.unscaledDeltaTime; 
            yield return null;
        }

        transform.localPosition = startPosition;
    }
}