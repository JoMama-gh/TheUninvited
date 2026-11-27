


using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GameManager : MonoBehaviour, IDragHandler {
    enum GameState { Menu, GameRunning };
    GameState gameState = GameState.Menu;
    
    [SerializeField] int currentDay = 0; // visible just for debug
    [SerializeField] int currentGuest = 0; // visible just for debug
    [SerializeField] List<DayData> days;

    public void Update() {
        if (gameState == GameState.Menu) {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) {
                StartGame();
            }
        }
        if (gameState == GameState.GameRunning) {
            UpdateDuringGame();
        }
    }

    void StartGame() {
        gameState = GameState.GameRunning;
        // TODO: Coroutine to run the days and in-between phases. 
        // Will pause during the guest being served (separate script)
        // and continue after.
        StartDay();
    }

    void StartDay() {
        
    }
    void UpdateDuringGame() {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            
        }        
    }

    public void OnDrag(PointerEventData eventData) {
        // Haetaan hiiren/sormen sijainti uudella Input Systemillä
        if (Pointer.current != null) {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            transform.position = mousePos;
        }
    }
}
