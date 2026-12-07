


using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;

public class GameManager : MonoBehaviour, IDragHandler {
    enum GameState { Menu, GameRunning };
    GameState gameState = GameState.Menu;

    
    //[SerializeField] 
    // [SerializeField] int currentDay = 0; // visible just for debug
    // [SerializeField] int currentGuest = 0; // visible just for debug
    [SerializeField] List<DayData> days;

    bool guestInteractionOver = false;
    public void EndGuestInteraction() {
        guestInteractionOver = true;
    }
    public void Update() {
        if (gameState == GameState.Menu) {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) {
                StartGame();
            }
        }
        else if (gameState == GameState.GameRunning) {
            UpdateDuringGame();
        }
    }
    
    void StartGame() {
        gameState = GameState.GameRunning;
        // TODO: Coroutine to run the days and in-between phases. 
        // Will pause during the guest being served (separate script)
        // and continue after.
        StartCoroutine(RunGame());
    }

    void UpdateDuringGame() {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            EndGuestInteraction();
        }        
    }

    IEnumerator RunGame() {
        // TODO: start-of-game events?
        print("Starting game");

        for (int day = 0; day < days.Count; day++) {
            yield return RunDay(days[day]);
        }

        print("Game over because days are over");
    }
    IEnumerator RunDay(DayData day) {
        // TODO: start day stuff
        for (int guestIdx = 0; guestIdx < day.arrivingGuests.Count; guestIdx++) {
            yield return RunGuest(day.arrivingGuests[guestIdx]);
        }
        // yield return new WaitUntil(() => dayOver);
        // TODO: end day stuff
    }

    IEnumerator RunGuest(GuestData guest) {
        print(guest.characterName + " entered the chat");
        // TODO: load guest data
        // TODO: animate entry
        // TODO: run guest entry dialogue 
        // TODO: spawn documents
        // TODO: enable guest interaction UI
        
        // wait for guest handling logic to call EndGuestInteraction()
        yield return new WaitUntil(() => guestInteractionOver);
        guestInteractionOver = false;
        
        // TODO: disable guest interaction UI
        // TODO: guest departure
        print(guest.characterName + " left the chat");
    }

    public void OnDrag(PointerEventData eventData) {
        // Haetaan hiiren/sormen sijainti uudella Input Systemillä
        if (Pointer.current != null) {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            transform.position = mousePos;
        }
    }
}
