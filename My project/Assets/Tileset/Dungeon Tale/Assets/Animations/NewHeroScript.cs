using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine.SceneManagement;

public class NewHeroScript : MonoBehaviour
{
    public float speed = 5f;
    public float minX;
    public float maxX;
    private float npcX = 4f;

    [Header("UI Dialogue")]
    public GameObject interactPrompt;
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;

    [Header("API")]
    public string apiKey = "sk-ant-...";
    public int stageIndex = 0;           // set theo màn chơi

    [Header("Typewriter")]
    public float typeSpeed = 0.03f;

    public float interactRange = 1f;

    private SpriteRenderer sr;
    private Animator animator;
    private bool isTalking = false;
    private bool isTyping = false;
    private bool hasSpoken = false;      // chỉ gọi API 1 lần

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        interactPrompt?.SetActive(false);
        dialogueBox?.SetActive(false);
    }

    void Update()
    {
        HandleMovement();
        CheckNearNPC();
        HandleDialogue();
    }

    void HandleMovement()
    {
        if (isTalking) return;

        float move = 0f;
        if (Keyboard.current.aKey.isPressed) move = -1f;
        else if (Keyboard.current.dKey.isPressed) move = 1f;

        float newX = Mathf.Clamp(transform.position.x + move * speed * Time.deltaTime, minX, maxX);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        animator?.SetBool("isWalking", move != 0);
        if (move > 0) sr.flipX = false;
        else if (move < 0) sr.flipX = true;

        // Thêm đoạn này
        if (newX >= maxX)
            SceneManager.LoadScene("Cutscene");
    }

    void CheckNearNPC()
    {
        if (isTalking) return;
        bool near = Mathf.Abs(transform.position.x - npcX) <= interactRange;
        // Ẩn prompt nếu đã nói rồi
        interactPrompt?.SetActive(near && !hasSpoken);
    }

    void HandleDialogue()
    {
        if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;

        bool near = Mathf.Abs(transform.position.x - npcX) <= interactRange;

        if (!isTalking && near && !hasSpoken)
        {
            hasSpoken = true;
            StartCoroutine(FetchAndDisplay());
        }
        else if (isTalking && !isTyping)
        {
            EndDialogue();
        }
    }

    IEnumerator FetchAndDisplay()
    {
        isTalking = true;
        interactPrompt?.SetActive(false);
        dialogueBox?.SetActive(true);
        dialogueText.text = "...";
        animator?.SetBool("isWalking", false);

        string prompt = stageIndex switch
        {
            0 => "Stage AWAKENING. The character just woke up with no memory. Write 2-3 mysterious sentences to open the story.",
            1 => "Stage TRIAL. The character faces their first challenge. Write 2-3 mildly ominous sentences.",
            2 => "Stage MEMORY. A first fragment surfaces — a name, a faded image. Write 2-3 poetic sentences.",
            3 => "Stage REVELATION. Hint at the character's true identity. Write 2-3 mysterious sentences.",
            _ => $"Stage {stageIndex}. Continue the amnesiac character's story. Write 2-3 mysterious sentences.",
        };

        string json = JsonUtility.ToJson(new RequestBody(prompt));

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";

        using var req = new UnityWebRequest(url, "POST");
        req.uploadHandler   = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type",      "application/json");

        yield return req.SendWebRequest();

        string text = req.result == UnityWebRequest.Result.Success
            ? JsonUtility.FromJson<ResponseBody>(req.downloadHandler.text)
                ?.candidates?[0]?.content?.parts?[0]?.text ?? "..."
            : "[Hello, traveler!, How's your journey going?...]";
        yield return StartCoroutine(Typewriter(text));
    }

    IEnumerator Typewriter(string text)
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
        isTyping = false;
        dialogueText.text += "\n\n<size=70%><color=#888888>[Space to close]</color></size>";
    }

    void EndDialogue()
    {
        isTalking = false;
        dialogueBox?.SetActive(false);
        dialogueText?.SetText("");
    }

    }
    // JSON classes — Gemini format
    [System.Serializable] class RequestBody {
        public Content[] contents;
        public SystemInstruction systemInstruction;
        public RequestBody(string prompt) {
            contents = new[] { new Content(prompt) };
            systemInstruction = new SystemInstruction("You are a mysterious narrator in a maze game. The protagonist has lost all memory and is slowly uncovering their true identity. Write short, poetic NPC dialogue in English. Only write the dialogue, no explanations.");
        }
    }
    [System.Serializable] class Content {
        public Part[] parts;
        public Content(string text) { parts = new[] { new Part(text) }; }
    }
    [System.Serializable] class Part {
        public string text;
        public Part(string t) { text = t; }
    }
    [System.Serializable] class SystemInstruction {
        public Part[] parts;
        public SystemInstruction(string text) { parts = new[] { new Part(text) }; }
    }
    [System.Serializable] class ResponseBody {
        public Candidate[] candidates;
    }
    [System.Serializable] class Candidate {
        public Content content;
    }
