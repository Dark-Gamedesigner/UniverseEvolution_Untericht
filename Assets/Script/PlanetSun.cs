using System;
using UnityEngine;

public class PlanetSun : MonoBehaviour{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int Level = 0;
    public GameObject Next;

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
                }
            }
        }
    }
}
