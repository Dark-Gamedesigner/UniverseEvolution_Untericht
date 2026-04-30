using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class Dropper : MonoBehaviour{
    
    // ToDo D Lässt bei Linksklick ein Objekt fallen 
    // ToDo D kann verschiedene Objekte fallen lassen
    // ToDo D zeigt an, welches Objekt er fallen lässt

    public float XRange = 4;
    public float YPos = 7;
    public GameObject NextItem;
    public GameObject[] Items;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        RollNewItem();
    }

    private void RollNewItem(){
        NextItem = Items[Random.Range(0, Items.Length)];
    }

    // Update is called once per frame
    void Update(){
        Move();

        if (Mouse.current.leftButton.wasPressedThisFrame){
            Instantiate(NextItem, transform.position, Quaternion.identity);
            RollNewItem();
        }
    }

    private void Move(){
        var MousePos = Mouse.current.position.value;
        var WorldPos = Camera.main.ScreenToWorldPoint(MousePos);
        WorldPos.z = 0;
        WorldPos.y = YPos;
        WorldPos.x = Math.Clamp(WorldPos.x, -XRange, +XRange);
        transform.position = WorldPos;
    }
}
