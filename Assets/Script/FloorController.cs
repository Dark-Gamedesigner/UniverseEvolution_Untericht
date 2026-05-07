using UnityEngine;

public class FloorController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        LoseTrigger.Failure.AddListener(OnFailure);
        ResetController.GameReset.AddListener(OnReset);
    }

    void OnFailure(){
        gameObject.SetActive(false);
    }

    void OnReset(){
        gameObject.SetActive(true);
    }
}
