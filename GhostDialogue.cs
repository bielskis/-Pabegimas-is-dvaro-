using System.Collections;
using UnityEngine;
using UnityEngine.UI;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-06
// Užklausa: Hey, I want you to generate me a script for the ghost dialogue thingy. 
//The idea is that it should track the game progress by checking specific events and 
//specific flags and give an answer accordingly. The player should be able to interact 
//with the "friendly ghost" which would open a small UI with multiple choice buttons
//where the player can ask who the ghost is or ask for help/hints. The ghost should
//give hints based on what part of the game the player is on, based on what evens
//and flags are already set skipping the previous flags if the further one is
//set. Meaning that if the player somehow brute forces progress without finding
//clues or something the hint system doesn't bug out.
//Rezultatas labai daug koreguotas ir plečiamas kūrybos eigoje.
public class GhostDialogue : Interactable
{
    [Header("UI")]
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private Text dialogueText;
    [SerializeField] private Button option1Button;
    [SerializeField] private Button option2Button;

    [Header("Button Labels")]
    [SerializeField] private string hintButtonText = "Ar gali man padėti?";
    [SerializeField] private string whoButtonText = "Kas tu toks?";
    [SerializeField] private string goodbyeButtonText = "Iki!";

    [Header("Basic Dialogue")]
    [TextArea] public string greeting = "Boo... Nebijok, aš čia, kad tau padėčiau";
    [TextArea] public string whoAreYouReply = "Kažkada šis dvaras buvo pilnas gyvybės, dabar likau tik aš ir dulkės...";

    [Header("Keys")]
    public string key1Id = "1";
    public string key2Id = "2";
    public string key3Id = "3";
    public string key4Id = "4";
    public string key5Id = "5";
    public string keyRoom1Id = "key_room_1";
    public string keyRoom2Id = "key_room_2";
    public string keyRoom3Id = "key_room_3";
    public string keyXId = "key_x";
    public string key6Id = "key6";

    [Header("Items")]
    public string hammerItemId = "hammer";
    public string axeItemId = "axe";
    public string torchItemId = "fire_source";

    [Header("Door / Exit IDs")]
    public string entranceSmallRoomDoorId = "manor_small_room";
    public string room1AExitId = "exit to 1_A";
    public string hallwayLeftSmallRoomDoorId = "hallway_left_door";
    public string room2AExitId = "exit to 2_A";
    public string room0CExitId = "PROGRESS";
    public string room1EExitId = "PROGRESS";
    public string smallRoom4DoorId = "0_D_4";
    public string room0BSmallRoomDoorId = "0_B_door";
    public string roomB2DoorId = "2_B_door";
    public string roomD2DoorId = "exit_to_2_D";
    public string secretRoomExitId = "from_0_B";

    [Header("Clues / Puzzle Flags")]
    public string paintingClue1Id = "painting_1";
    public string safeOpenedClueId = "safe_opened";
    public string furnaceSolvedFlagId = "0_A_unlock";
    public string candlePaintingClueId = "painting_2";
    public string candlePuzzleSolvedFlagId = "candle_puzzle_solved";

    public string hammerFoundFlagId = "hammer_found";
    public string vasePuzzleDoneFlagId = "hammer_used_up_on_vases";

    public string axeFoundFlagId = "axe";
    public string axeUsedFlagId = "axe_broken";

    public string secondCandlePuzzleSolvedFlagId = "candle_puzzle_basement_solved";
    public string fountainActivatedFlagId = "fountain_activated";
    public string portraitPuzzleSolvedFlagId = "portrait_plant_puzzle_solved";

    public string torchFoundFlagId = "fire_source";
    public string finalFireRitualSolvedFlagId = "final_fire_redistributed";

    [Header("Hints")]
    [TextArea] public string hintFindKey1 = "Nagi... dar tik pati pradžia, tyrinėk...";
    [TextArea] public string hintUnlockEntranceSmallRoom = "Šis raktas atrodo, kaip nuo durų...";
    [TextArea] public string hintFindPaintingClue1 = "Kiek daug gražių paveikslų šiame dvare...";
    [TextArea] public string hintOpenSafe = "Skaičiai, skaičiai, skaičiai... Ką jie galėtų reikšti?...";
    [TextArea] public string hintGetKey2 = "Ar nieko nepalikai prie seifo?";
    [TextArea] public string hintUnlock1A = "Šis raktas... jis turėtų tave nuvesti toliau...";
    [TextArea] public string hintFindKey3 = "Knygos yra išminties šaltinis, o gal ne tik išminties?...";
    [TextArea] public string hintUnlockHallwayLeftSmallRoom = "Hmm, raktas... atrodo, kaip nuo durų...";
    [TextArea] public string hintFindKey4 = "Dar vienas raktas... Labai panašus į praeitą...";
    [TextArea] public string hintUnlock2A = "Jau pats laikas pakilti į viršų...";

    [TextArea] public string hintFurnaces = "Brr, ar jauti, kaip ten šalta?";
    [TextArea] public string hintFindCandleClue = "Ahh prisiminimai... Šie paveikslai padeda jų nepamiršti.";
    [TextArea] public string hintSolveCandles = "Penkios liepsnos, bet ne visom lemta degti... Kur aš tai jau mačiau?";
    [TextArea] public string hintFindHammer = "Naudingas įrankis slepiasi tarp medinių lentynų...";
    [TextArea] public string hintBreakVases = "Labai įtartinai pastatytos vazos... Plaktukas turėtų atskleisti kodėl.";
    [TextArea] public string hintGetKey5 = "Sudaužytas porcelianas palieka daugiau nei dulkes.";
    [TextArea] public string hintUnlock0C1E = "Šis raktas surūdijęs atrodo, kaip nuo rūsio...";

    [TextArea] public string hintFindAxe = "Kai nerandi raktų gali praversti aštresnis įrankis.";
    [TextArea] public string hintBreakBarrels = "Tos statinės apačioje... Jų per daug";
    [TextArea] public string hintFindRoomKeys = "Kažkas iškrito iš statinių...";

    [TextArea] public string hintSecondCandlePuzzle = "Gal reiktų uždegti žvakes kambariuose... Gal reiktų užgesinti...";
    [TextArea] public string hintFindKeyX = "Naujai atsivėręs kambarys neturėtų likti neapžiūrėtas.";
    [TextArea] public string hintUnlock0BSmallRoom = "Tas raktas turėtų vesti prie kambario, kur ugnis elgiasi keistai...";
    [TextArea] public string hintFindKey6 = "Mažame kambarėlyje dar liko vienas svarbus raktas.";
    [TextArea] public string hintUnlockB2 = "Naujas raktas turėtų atverti kelią į dar netyrinėtas dvaro vietas.";

    [TextArea] public string hintFountain = "Vanduo šiame dvare ne visada teka be priežasties.";
    [TextArea] public string hintSolvePortraitPuzzle = "Princesė visada mėgo savo augalus. Jos portretas turėtų žiūrėti, kaip jie žydi.";
    [TextArea] public string hintUnlockD2 = "Paveikslai parodė kelią. Durys atsirakino.";

    [TextArea] public string hintFindTorch = "Liepsna negali būti sunaikinta — tik paskirstyta. Surask, kuo ją pernešti.";
    [TextArea] public string hintLightFireplaces = "Ne viena liepsna turi ryti visą dvarą. Paskirstyk ją po židinius.";
    [TextArea] public string hintEnterSecretRoom = "Ugnis nurimo. Paskutinis praėjimas laukia tavęs.";
    [TextArea] public string hintDefault = "Šis raktas... šis raktas... šis...";

    private bool inDialogue;
    private PlayerClickMovement playerMovement;

    private void Start()
    {
        FindPlayerMovement();

        if (dialogueUI)
            dialogueUI.SetActive(false);
    }

    public override void Interact()
    {
        if (inDialogue) return;

        FindPlayerMovement();
        inDialogue = true;

        if (playerMovement)
        {
            playerMovement.CancelMovement();
            playerMovement.enabled = false;
        }

        if (dialogueUI)
            dialogueUI.SetActive(true);

        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        dialogueText.text = greeting;

        option1Button.gameObject.SetActive(true);
        option2Button.gameObject.SetActive(true);

        SetButtonText(option1Button, hintButtonText);
        SetButtonText(option2Button, whoButtonText);

        option1Button.onClick.RemoveAllListeners();
        option2Button.onClick.RemoveAllListeners();

        option1Button.onClick.AddListener(ShowHint);
        option2Button.onClick.AddListener(ShowWhoReply);
    }

    private void ShowHint()
    {
        dialogueText.text = GetProgressHint();

        SetButtonText(option1Button, hintButtonText);
        SetButtonText(option2Button, goodbyeButtonText);

        option1Button.onClick.RemoveAllListeners();
        option2Button.onClick.RemoveAllListeners();

        option1Button.onClick.AddListener(ShowHint);
        option2Button.onClick.AddListener(CloseDialogue);
    }

    private void ShowWhoReply()
    {
        dialogueText.text = whoAreYouReply;

        SetButtonText(option1Button, hintButtonText);
        SetButtonText(option2Button, goodbyeButtonText);

        option1Button.onClick.RemoveAllListeners();
        option2Button.onClick.RemoveAllListeners();

        option1Button.onClick.AddListener(ShowHint);
        option2Button.onClick.AddListener(CloseDialogue);
    }

    private string GetProgressHint()
    {
        if (!HasKey(key1Id)) return hintFindKey1;
        if (!IsDoorUnlocked(entranceSmallRoomDoorId)) return hintUnlockEntranceSmallRoom;

        if (!HasClue(safeOpenedClueId))
        {
            if (!HasClue(paintingClue1Id))
                return hintFindPaintingClue1;

            return hintOpenSafe;
        }

        if (!HasKey(key2Id)) return hintGetKey2;
        if (!IsDoorUnlocked(room1AExitId)) return hintUnlock1A;

        if (!HasKey(key3Id)) return hintFindKey3;
        if (!IsDoorUnlocked(hallwayLeftSmallRoomDoorId)) return hintUnlockHallwayLeftSmallRoom;

        if (!HasKey(key4Id)) return hintFindKey4;
        if (!IsDoorUnlocked(room2AExitId)) return hintUnlock2A;

        if (!HasFlag(furnaceSolvedFlagId)) return hintFurnaces;

        if (!HasFlag(candlePuzzleSolvedFlagId))
        {
            if (!HasClue(candlePaintingClueId))
                return hintFindCandleClue;

            return hintSolveCandles;
        }

        if (!HasFlag(vasePuzzleDoneFlagId))
        {
            if (!HasFlag(hammerFoundFlagId) && !HasItem(hammerItemId))
                return hintFindHammer;

            return hintBreakVases;
        }

        if (!HasKey(key5Id)) return hintGetKey5;

        if (!IsDoorUnlocked(room0CExitId) || !IsDoorUnlocked(room1EExitId))
            return hintUnlock0C1E;

        if (!HasFlag(axeUsedFlagId))
        {
            if (!HasFlag(axeFoundFlagId) && !HasItem(axeItemId))
                return hintFindAxe;

            return hintBreakBarrels;
        }

        if (!HasKey(keyRoom1Id) || !HasKey(keyRoom2Id) || !HasKey(keyRoom3Id))
            return hintFindRoomKeys;

        if (!HasFlag(secondCandlePuzzleSolvedFlagId))
            return hintSecondCandlePuzzle;

        if (!HasKey(keyXId)) return hintFindKeyX;
        if (!IsDoorUnlocked(room0BSmallRoomDoorId)) return hintUnlock0BSmallRoom;
        if (!HasKey(key6Id)) return hintFindKey6;
        if (!IsDoorUnlocked(roomB2DoorId)) return hintUnlockB2;

        if (!HasFlag(fountainActivatedFlagId)) return hintFountain;
        if (!HasFlag(portraitPuzzleSolvedFlagId)) return hintSolvePortraitPuzzle;

        if (!HasFlag(finalFireRitualSolvedFlagId))
        {
            if (!HasFlag(torchFoundFlagId) && !HasItem(torchItemId))
                return hintFindTorch;

            return hintLightFireplaces;
        }

        return hintEnterSecretRoom;
    }

    private bool HasKey(string keyId)
    {
        return Inventory.Instance != null && Inventory.Instance.HasKey(keyId);
    }

    private bool HasItem(string itemId)
    {
        return Inventory.Instance != null && Inventory.Instance.HasItem(itemId);
    }

    private bool IsDoorUnlocked(string doorId)
    {
        return Inventory.Instance != null && Inventory.Instance.IsDoorUnlocked(doorId);
    }

    private bool HasClue(string clueId)
    {
        return Inventory.Instance is IClueLog log && log.HasClue(clueId);
    }

    private bool HasFlag(string flagId)
    {
        return GameState.I != null && GameState.I.HasFlag(flagId);
    }

    private void CloseDialogue()
    {
        if (dialogueUI)
            dialogueUI.SetActive(false);

        inDialogue = false;
        StartCoroutine(ReEnablePlayerNextFrame());
    }

    private IEnumerator ReEnablePlayerNextFrame()
    {
        yield return null;

        if (playerMovement)
            playerMovement.enabled = true;
    }

    private void FindPlayerMovement()
    {
        if (playerMovement) return;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player)
            playerMovement = player.GetComponent<PlayerClickMovement>();
    }

    private void SetButtonText(Button button, string text)
    {
        if (!button) return;

        Text buttonText = button.GetComponentInChildren<Text>();
        if (buttonText)
            buttonText.text = text;
    }
}