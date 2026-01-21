using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class StoryIntroController : MonoBehaviour
{
    [Header("Story Data")]
    public StorySlide[] slides;

    [Header("UI")]
    public Image storyImage;
    public Text dialogueText;

    int index = 0;

    bool isTyping = false;
    Coroutine typingCoroutine;

    void Start()
    {

        ShowSlide();
                AudioManager.Instance.PlayBGM(AudioManager.Instance.menuBgm);

    }

    void Update()
    {
    if (!Input.anyKeyDown) return;

    if (isTyping)
    {
        // Skip animation → hiện full text
        StopCoroutine(typingCoroutine);
        dialogueText.text = slides[index].dialogue;
        isTyping = false;
    }
    else
    {
        NextSlide();
    }
}

    void ShowSlide()
    {
        storyImage.sprite = slides[index].image;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeText(slides[index].dialogue)
        );
    }

    void NextSlide()
    {
        index++;

        if (index >= slides.Length)
        {
            // chuyển sang gameplay
            SceneManager.LoadScene("LevelPicker");
            return;
        }

        ShowSlide();
    }

    IEnumerator TypeText(string text)
{
    isTyping = true;
    dialogueText.text = "";

    foreach (char c in text)
    {
        dialogueText.text += c;
        yield return new WaitForSeconds(0.03f);
    }

    isTyping = false;
}
}
