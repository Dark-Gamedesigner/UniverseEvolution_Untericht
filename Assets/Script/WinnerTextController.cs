using TMPro;
using UnityEngine;

public class WinnerTextController : MonoBehaviour
{

    private TextMeshProUGUI _textMeshPro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        _textMeshPro = GetComponent<TextMeshProUGUI>();
        _textMeshPro.enabled = false;
        PlanetSun.GameWin.AddListener(onGameWin);
        ResetController.GameReset.AddListener(OnGameReset);
    }

    void OnGameReset(){
        _textMeshPro.enabled = false;
    }

    void onGameWin(){
        _textMeshPro.enabled = true;
    }
}
