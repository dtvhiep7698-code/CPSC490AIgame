// NPCNarrator.cs
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.InputSystem;
using System.Collections;
using System.Text;
using TMPro;

public class NPCNarrator : MonoBehaviour
{
    [Header("API")]
    public string apiKey = "sk-ant-...";

    [Header("UI — kéo từ scene vào")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcNameText;
    public TextMeshProUGUI dialogueText;

    [Header("Typewriter")]
    public float typeSpeed = 0.03f;

    private bool isTyping = false;

    void Update()
    {
        // Nhấn Space khi đang đọc → đóng panel
        if (dialoguePanel.activeSelf && !isTyping)
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                dialoguePanel.SetActive(false);
    }

    public void TriggerNPC(int stage, string npcName)
    {
        dialoguePanel.SetActive(true);
        npcNameText.text = npcName.ToUpper();
        dialogueText.text = "...";
        StartCoroutine(FetchAndDisplay(stage));
    }

    IEnumerator FetchAndDisplay(int stage)
    {
        string json = JsonUtility.ToJson(new RequestBody(BuildPrompt(stage)));

        using var req = new UnityWebRequest("https://api.anthropic.com/v1/messages", "POST");
        req.uploadHandler   = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type",      "application/json");
        req.SetRequestHeader("x-api-key",         apiKey);
        req.SetRequestHeader("anthropic-version", "2023-06-01");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            dialogueText.text = "[Không thể kết nối người kể chuyện]";
            yield break;
        }

        var response = JsonUtility.FromJson<ResponseBody>(req.downloadHandler.text);
        string text = response?.content?[0]?.text ?? "...";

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
        // Gợi ý đóng
        dialogueText.text += "\n\n<size=70%><color=#888888>[Space để đóng]</color></size>";
    }

    string BuildPrompt(int stage) => stage switch
    {
        0 => "Stage: AWAKENING. The character just woke up with no memory. Write 2-3 mysterious sentences to open the story in English.",
        1 => "Stage: TRIAL. The character faces their first challenge. Write 2-3 mildly threatening sentences in English.",
        2 => "Stage: MEMORY. The first memory fragment surfaces — a name, a faded image. Write 2-3 sentences in English.",
        3 => "Stage: REVELATION. Hint further at the character's true identity. Write 2-3 mysterious sentences in English.",
        _ => $"Stage {stage}. Continue the story of the amnesiac character. Write 2-3 mysterious sentences in English.",
    };

    // JSON classes
    [System.Serializable] class RequestBody {
        public string model = "claude-sonnet-4-20250514";
        public int max_tokens = 300;
    public string system = "You are a mysterious narrator in a maze game. The protagonist has lost all memory and is slowly uncovering their true identity. Write short, poetic NPC dialogue in English. Only write the dialogue, no explanations.";        public Message[] messages;
        public RequestBody(string prompt) { messages = new[] { new Message(prompt) }; }
    }
    [System.Serializable] class Message {
        public string role = "user"; public string content;
        public Message(string c) { content = c; }
    }
    [System.Serializable] class ResponseBody { public ContentBlock[] content; }
    [System.Serializable] class ContentBlock { public string text; }
}