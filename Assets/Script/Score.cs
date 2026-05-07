using System;
using UnityEngine;

public class Score : MonoBehaviour
{
    public int Punkte = 0;
    

    private void Start(){
        PlanetSun.Merge.AddListener(OnMerge);
    }

    void OnMerge(int Level, Vector3 Position){
       
        Punkte++;
    }
}
