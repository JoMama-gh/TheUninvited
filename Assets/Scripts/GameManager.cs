


using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Search;

public class GameManager : MonoBehaviour {
    enum GameState { Menu, GameRunning };
    GameState gameState = GameState.Menu;
    enum GuestOutCome { Undisided, Welcome, Nope };
    GuestOutCome current = GuestOutCome.Undisided;

    [SerializeField] Image guestVisual;
    [SerializeField] Dialogues dialogues;
    [SerializeField] TextMeshProUGUI InvitationTexts;
    [SerializeField] Image InvitationPicture;

    [SerializeField] TextMeshProUGUI VerificationTexts;
    [SerializeField] TextMeshProUGUI LicenceTexts;
    [SerializeField] TextMeshProUGUI Datetext;
    [SerializeField] TextMeshProUGUI Crystalsmoketext;
    [SerializeField] TextMeshProUGUI scrollText;
    [SerializeField] TextMeshProUGUI rulebookText;

    [SerializeField] List<GameObject> eveningUIObjects = new List<GameObject>();
    public Animator crystalballanimator;
    public Animator bell;
    public Animator crowdcoming;
    public Animator guestToMoat;
    public Animator guestToParty;
    public Animator stamp;
    public GameObject crystalballsmoke;
    public GameObject Gameopeningimage;
    public GameObject GameopeningTexts;
    public GameObject MorningImageDay1;
    public GameObject InstructionsImage;


    // [SerializeField] int currentDay = 0; // visible just for debug
    // [SerializeField] int currentGuest = 0; // visible just for debug
    [SerializeField] List<DayData> days;

    bool guestInteractionOver = false;
    bool UIdialogopen = false;
    public void EndGuestInteraction() {
        guestInteractionOver = true;
    }
    
    public void ClosingUIdialog()
    {
        UIdialogopen = false;
    }

    void Start()
    {
        StartGame();

    }
    public void Update() {
        if (gameState == GameState.Menu) {
 {
            }
        }
        else if (gameState == GameState.GameRunning) {
            UpdateDuringGame();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            crystalballanimator.Play("CrystalBall_Animation");
        }
    }

    void StartGame() {
        gameState = GameState.GameRunning;
        // TODO: Coroutine to run the days and in-between phases. 
        // Will pause during the guest being served (separate script)
        // and continue after.
        Gameopeningimage.SetActive(true);
        UIdialogopen = true;
        StartCoroutine(RunGame());
    }

    void UpdateDuringGame() {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            //EndGuestInteraction();
        }
    }

    IEnumerator RunGame() {
        AudioFW.PlayLoop("GameEndHappy");
        // TODO: start-of-game events?
        print("Starting game");
        yield return new WaitUntil(() => !UIdialogopen);


        Gameopeningimage.SetActive(false);
        GameopeningTexts.SetActive(true);
        UIdialogopen = true;
        yield return new WaitUntil(() => !UIdialogopen);
        GameopeningTexts.SetActive(false);
      
        MorningImageDay1.SetActive(true);
        UIdialogopen = true;
        yield return new WaitUntil(() => !UIdialogopen);
        MorningImageDay1.SetActive(false);

        InstructionsImage.SetActive(true);
        UIdialogopen = true;
        yield return new WaitUntil(() => !UIdialogopen);
        InstructionsImage.SetActive(false);
        AudioFW.StopLoop("GameEndHappy");


        for (int day = 0; day < days.Count; day++) {
            yield return RunDay(days[day]);
        }

        print("Game over because days are over");
    }
    IEnumerator RunDay(DayData day)
    {
        AudioFW.PlayLoop("DayStart");
        crowdcoming.Play("Crowd-coming",0,0);
        // TODO: play animation
        scrollText.text = day.scrolldata.text;
        rulebookText.text = day.rulebookdata.text;
        Datetext.text = day.date;
        yield return new WaitForSeconds(5f); // wait for animation / DayStart sound

        AudioFW.PlayLoop("GameBackground");
        // TODO: start day stuff
        for (int guestIdx = 0; guestIdx < day.arrivingGuests.Count; guestIdx++) {
            yield return RunGuest(day.arrivingGuests[guestIdx]);
        }
        AudioFW.StopLoop("GameBackground");

        yield return new WaitForSeconds(1f);
        // yield return new WaitUntil(() => dayOver);
        // TODO: end day stuff
        //var eveningImage = GameObject.Find(day.eveningImageObjName);
        var eveningImage = eveningUIObjects.Find(x => x.name == day.eveningImageObjName);
        if (eveningImage != null)
        {
            eveningImage.SetActive(true);
            UIdialogopen = true;
            yield return new WaitUntil(() => !UIdialogopen);
            eveningImage.SetActive(false);
        }

    }

    IEnumerator RunGuest(GuestData guest)
    {
        yield return new WaitForSeconds(2f);
        AudioFW.Play("Bell");

        bell.Play("Bell-animation");
        yield return new WaitForSeconds(4f);
  


        current = GuestOutCome.Undisided;
        print(guest.characterName + " entered the chat");
        guestVisual.gameObject.SetActive(true);
        guestVisual.sprite = guest.photo;
        dialogues.LoadNewDialogue(guest.dialogue);

        // TODO: load guest data
        // TODO: animate entry
        // TODO: run guest entry dialogue 

        yield return dialogues.RunDialogue(dialogues.beginLines);


        // TODO: spawn documents
        var inv = guest.invitation;
        if (inv != null)
        {
            InvitationTexts.transform.parent.gameObject.SetActive(true);
            InvitationTexts.text = inv.personName +
                "\n" + inv.title.name +
                "\n" + inv.region.regionName + 
                "\n" + inv.expirationDate;

            InvitationPicture.sprite = inv.picture;
        }

        var ver = guest.weaponCertificate;
        if (ver != null)
        {
            VerificationTexts.transform.parent.gameObject.SetActive(true);
            VerificationTexts.text = ver.personName +
                "\n" + ver.weapon;
        }

        var lic = guest.workLicense;
        if (lic != null)
        {
            LicenceTexts.transform.parent.gameObject.SetActive(true);
            LicenceTexts.text = lic.personName +
                "\n" + lic.title;
        }

        // TODO: enable guest interaction UI

        // wait for guest handling logic to call EndGuestInteraction()
        yield return new WaitUntil(() => guestInteractionOver);
        guestInteractionOver = false;

        if (current == GuestOutCome.Nope)
        {
            guestToMoat.Play("GuestToMoat0000", 0, 0);

        }
        if (current == GuestOutCome.Welcome)
        {
            guestToParty.Play("GuestToParty0000", 0, 0);

        }

        yield return new WaitForSeconds(0.2f);
        // TODO: disable guest interaction UI
        InvitationTexts.transform.parent.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.2f);
        LicenceTexts.transform.parent.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.2f);
        LicenceTexts.transform.parent.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.2f);


        if (current == GuestOutCome.Undisided)
            Debug.LogError("no decision for guest");

        // TODO: run game logic based on decision
        // dialogs etc!

        // TODO: guest departure
        guestVisual.gameObject.SetActive(false);
        dialogues.ClearDialog();
        print(guest.characterName + " left the chat");

        if ((current == GuestOutCome.Welcome && !guest.shouldAllowIn)
            ||
            (current == GuestOutCome.Nope && guest.shouldAllowIn))


        {
            AudioFW.Play("CrystalBall");
            yield return new WaitForSeconds(0.5f);
            Crystalsmoketext.text = guest.crystalFailText.text;
            Crystalsmoketext.transform.parent.gameObject.SetActive(true);
            crystalballanimator.Play("CrystalBall_Animation");
            yield return new WaitForSeconds(5f);
            Crystalsmoketext.transform.parent.gameObject.SetActive(false);

        }

    }
public bool shouldAllowIn = true;


    

    public void LetGuestIn(bool allowed)
    {
        if (allowed)
        {
            AudioFW.Play("Seal");
            stamp.Play("StampTool0000");
            current = GuestOutCome.Welcome;

        }
        else { current = GuestOutCome.Nope;
            AudioFW.Play("Handle");
        }
        



    }
}
   
