using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class LoseTrigger : MonoBehaviour
{
    public static UnityEvent Failure = new();
    private AudioSource _audioSource;

    private void OnTriggerEnter2D(Collider2D other){
        Failure.Invoke();
        _audioSource.Play();
    }

    private void OnTriggerExit2D(Collider2D other){
        Destroy(other.gameObject);
    }

    private void Start(){
        _audioSource = GetComponent<AudioSource>();
    }
}
