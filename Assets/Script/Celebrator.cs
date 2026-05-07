using UnityEngine;

public class Celebrator : MonoBehaviour
{

    public GameObject Confetti;

    private AudioSource _audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        PlanetSun.Merge.AddListener(OnMerge);
        _audioSource = GetComponent<AudioSource>();
    }

    public void OnMerge(int Level, Vector3 Position){
        _audioSource.Play();
        for (int i = 0; i < Level; i++){
            Instantiate(Confetti, Position, Quaternion.identity);
        }
    }
}
