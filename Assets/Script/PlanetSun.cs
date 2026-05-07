using System;
using UnityEngine;
using UnityEngine.Events;

public class PlanetSun : MonoBehaviour{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int Level = 0;
    public GameObject Next;
    public static UnityEvent<int, Vector3> Merge = new();
    public static UnityEvent GameWin = new();

    private void Start(){
        ResetController.GameReset.AddListener(OnReset);
    }

    private void OnReset(){
        Destroy(gameObject);
    }

    private void OnDestroy(){
        ResetController.GameReset.RemoveListener(OnReset);
    }
    // Event, das gefeuert wird, wenn 2 Bällesich verbinden Parameter: int Level, Vector3 Position

    private void OnCollisionEnter2D(Collision2D other){
        var otherGalactic = other.gameObject.GetComponent<PlanetSun>();
        //var deklariert eine Variable, dessen Typ vom Kontext ermittelt wird
        // in diesem Fall "PlanetSun"
            // Wir holen vom anderem Collider das gameObject
                // Und holen uns davon einen Component vom Typen "PlanetSun"

        if (otherGalactic == null){
            
        }
        // Debug.Log("Ich habe einen Ball berührt!");
        if (Level == otherGalactic.Level){
            // Debug.Log($"Und wir sind vom selben Level ({Level}");
            Destroy(gameObject);
            if(Next != null){
                if (gameObject.GetInstanceID() > other.gameObject.GetInstanceID()){
                    Vector3 middle = Vector3.Lerp(transform.position, other.transform.position, 0.5f);
                    Instantiate(Next, transform.position, Quaternion.identity);
                    Merge.Invoke(Level+1, middle);
                    if (Level +1 >= 11){
                        GameWin.Invoke();
                    }
                    
                }
            }
            else{                                                                   // else geht davon aus, dass wenn next null ist, wir am Ende unserer Kette sind 
                GameWin.Invoke();
            }
        }
    }
}
