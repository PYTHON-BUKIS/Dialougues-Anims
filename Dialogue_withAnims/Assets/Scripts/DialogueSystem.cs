using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueSystem : MonoBehaviour
{
    [Header("for text")]
    [SerializeField] private Dialouge[] dialouges;
    [SerializeField] private TextMeshProUGUI npcNametxt;
    [SerializeField] private TextMeshProUGUI npcConvotxt;

    [Header("for characters")]
    [SerializeField] private Image npcOneImage;
    [SerializeField] private Image npcTwoImage;
    [SerializeField] private Sprite CrownSprite;
    [SerializeField] private Sprite AtlasSprite;

    [Header("for everything else")]
    private int dialogueCount = 0;
    private bool isEven = false;
    [SerializeField] private float convoSpeed = 0.03f;

    private const string CROWN = "Crown";
    private const string ATLAS = "Atlas";

    private Coroutine typingCoroutine;
    private bool isTyping = false;

    private void Start()
    {
        ProcessDialogue(0);
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isTyping)
            {
                SkipTyping();
            }
            else if (dialogueCount != dialouges.Length - 1)
            {
                ProcessDialogue(1);
            }
        }
    }

    public void ProcessDialogue(int count)
    {
        dialogueCount += count;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        {
            ChangeImageSprite();
            ChangeImageColor();
            npcConvotxt.gameObject.SetActive(true);
            npcNametxt.text = dialouges[dialogueCount].npcNames;
            typingCoroutine = StartCoroutine(StartDialouge(npcConvotxt));
        }
    }

    private void ChangeImageSprite()
    {
        if (dialogueCount <= 15)
        {
            if (dialouges[dialogueCount].npcNames == CROWN)
            {
                npcOneImage.sprite = CrownSprite;
                isEven = false;
            }
            else if (dialouges[dialogueCount].npcNames == ATLAS)
            {
                npcTwoImage.sprite = AtlasSprite;
                isEven = true;
            }
        }
    }

    private void ChangeImageColor()
    {
        if (dialogueCount <= 15)
        {
            if (!isEven)
            {
                if (!npcOneImage.gameObject.activeInHierarchy)
                    npcOneImage.gameObject.SetActive(true);
                npcOneImage.color = GetColorFromString("FFFFFF");
                npcTwoImage.color = GetColorFromString("666262");
                return;
            }
            if (!npcTwoImage.gameObject.activeInHierarchy)
                npcTwoImage.gameObject.SetActive(true);
            npcOneImage.color = GetColorFromString("666262");
            npcTwoImage.color = GetColorFromString("FFFFFF");
            return;
        }
        npcOneImage.color = GetColorFromString("FFFFFF");
        npcTwoImage.color = GetColorFromString("FFFFFF");
    }

    private int HexToDec(string hex)
    {
        return System.Convert.ToInt32(hex, 16);
    }

    private float HexToFloatNormalized(string hex)
    {
        return HexToDec(hex) / 255f;
    }

    private Color GetColorFromString(string hexString)
    {
        float red = HexToFloatNormalized(hexString.Substring(0, 2));
        float green = HexToFloatNormalized(hexString.Substring(2, 2));
        float blue = HexToFloatNormalized(hexString.Substring(4, 2));
        return new Color(red, green, blue);
    }

    IEnumerator StartDialouge(TextMeshProUGUI dialogueUIText)
    {
        isTyping = true;
        dialogueUIText.text = string.Empty;

        foreach (char letter in dialouges[dialogueCount].npcDialogue)
        {
            dialogueUIText.text += letter;
            yield return new WaitForSeconds(convoSpeed);
        }

        isTyping = false;
    }

    private void SkipTyping()
    {
        StopCoroutine(typingCoroutine);
        npcConvotxt.text = dialouges[dialogueCount].npcDialogue;
        isTyping = false;
    }
}

[System.Serializable]
public class Dialouge
{
    public string npcNames;
    [TextArea(3, 10)]
    public string npcDialogue;
}

