using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DiceSequence : MonoBehaviour
{
    [Header("References")]
    public GameObject diceObject;       // GameObject chứa dice_0 + Animator
    public Animator diceAnimator;

    [Header("Settings")]
    public float holdDuration = 3f;     // dừng bao lâu sau khi xúc xắc dừng
    public string nextScene = "Cutscene";

    public void Play()
    {
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        diceObject.SetActive(true);
        diceAnimator.Play("dice");      // tên đúng với tên clip

        yield return new WaitForSeconds(holdDuration);

        diceObject.SetActive(false);
        SceneManager.LoadScene(nextScene);
    }
}
