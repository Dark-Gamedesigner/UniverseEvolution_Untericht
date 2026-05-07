using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevelPhysics2D;
using Random = UnityEngine.Random;

public class Dropper : MonoBehaviour{
    
    // ToDo D Lässt bei Linksklick ein Objekt fallen 
    // ToDo D kann verschiedene Objekte fallen lassen
    // ToDo D zeigt an, welches Objekt er fallen lässt

    private SpriteRenderer _spriteRenderer;
    public float XRange = 4;
    public float YPos = 7;
    public GameObject NextItem;
    public GameObject[] Items;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        _spriteRenderer = GetComponent<SpriteRenderer>();
        RollNewItem();
    }

    private void RollNewItem(){
        NextItem = Items[Random.Range(0, Items.Length)];                                            //Wähle ein zufällige Element aus der Itemliste und setze es auf NextItem
        SpriteRenderer nextItemRenderer = NextItem.GetComponentInChildren<SpriteRenderer>();        // Hole den SpriteRenderer des NextItem 
        this._spriteRenderer.color = nextItemRenderer.color;                                        //sprites (zum einwechseln)     // Kopiere den sprite auf mich selbst
        transform.localScale = NextItem.transform.localScale;                                       // Kopiere den Sprite auf mich selbst
    }

    // Update is called once per frame
    void Update(){
        Move();

        if (Mouse.current.leftButton.wasPressedThisFrame){
            SpawnNext();
        }
    }

    private void SpawnNext(){
        Instantiate(NextItem, transform.position, Quaternion.identity);
        RollNewItem();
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
