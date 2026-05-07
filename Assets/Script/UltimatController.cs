using UnityEngine;
using UnityEngine.InputSystem;

public class UltimatController : MonoBehaviour
{
    private float _charge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetController.GameReset.AddListener(OnReset);
        PlanetSun.Merge.AddListener(OnMerge);
    }

    private void OnMerge(int level, Vector3 position){
        _charge += 0.015f;
        if (_charge > 1) _charge = 1;
        UpdateUI();
    }

    private void UpdateUI(){
        // TODO
    }

    private void OnReset(){
        _charge = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (_charge >= 1 && Mouse.current.rightButton.wasPressedThisFrame){
            bool succesful = false;
            Vector3 MousePosInWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            var hits = Physics2D.OverlapCircleAll(MousePosInWorld, 0.1f);
            foreach (var hit in hits){
                PlanetSun planetSun = hit.gameObject.GetComponent<PlanetSun>();
                if(planetSun == null) continue;
                Destroy(hit.gameObject);
                succesful = true;
                break;
            }
        }
    }
}
