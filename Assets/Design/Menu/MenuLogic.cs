using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuLogic : MonoBehaviour
{
    // this is the ugliest code i done ever wrote
    [Header ("Animators")]
    [SerializeField] Animator logo;
    [SerializeField] Animator startButtonAnimator;
    [SerializeField] Animator controlsButtonAnimator;
    [SerializeField] Animator creditsButtonAnimator;
    [SerializeField] Animator exitButtonAnimator;
    [SerializeField] Animator returnButtonAnimator;

    [SerializeField] Animator controlsHeaderAnimator;
    [SerializeField] Animator controlsTextAnimator;

    [SerializeField] Animator creditsHeaderAnimator;
    [SerializeField] Animator creditsTextAnimator;

    [Header ("Button Components")]
    [SerializeField] Button startButton;
    [SerializeField] Button controlsButton;
    [SerializeField] Button creditsButton;
    [SerializeField] Button exitButton;
    [SerializeField] Button returnButton;

    private bool isControlsOpen;
    private bool isCreditsOpen;

    void Start()
    {
        isControlsOpen = false;
        isCreditsOpen = false;
    }

    public void StartGame()
    {
        AkSoundEngine.StopAll();
        SceneManager.LoadScene(1);

        startButton.interactable = false;
    }

    public void UIElementsExit()
    {
        logo.SetTrigger("ExitScene");
        startButtonAnimator.SetTrigger("ExitScene");
        controlsButtonAnimator.SetTrigger("ExitScene");
        creditsButtonAnimator.SetTrigger("ExitScene");
        exitButtonAnimator.SetTrigger("ExitScene");

        returnButtonAnimator.SetTrigger("EnterScene");

        startButton.interactable = false;
        controlsButton.interactable = false;
        creditsButton.interactable = false;
        exitButton.interactable = false;

        returnButton.interactable = true;
    }

    IEnumerator ElementsEnter()
    {
        returnButtonAnimator.SetTrigger("ExitScene");
        returnButton.interactable = false;

        yield return new WaitForSeconds(.75f);

        logo.SetTrigger("EnterScene");
        startButtonAnimator.SetTrigger("EnterScene");
        controlsButtonAnimator.SetTrigger("EnterScene");
        creditsButtonAnimator.SetTrigger("EnterScene");
        exitButtonAnimator.SetTrigger("EnterScene");

        startButton.interactable = true;
        controlsButton.interactable = true;
        creditsButton.interactable = true;
        exitButton.interactable = true;
    }

    public void Controls()
    {
        isControlsOpen = true;
        UIElementsExit();

        controlsHeaderAnimator.SetTrigger("EnterScene");
        controlsTextAnimator.SetTrigger("EnterScene");
    }

    void CloseControls()
    {
        isControlsOpen = false;

        controlsHeaderAnimator.SetTrigger("ExitScene");
        controlsTextAnimator.SetTrigger("ExitScene");

        StartCoroutine(ElementsEnter());
    }

    public void Credits()
    {
        isCreditsOpen = true;
        UIElementsExit();

        creditsHeaderAnimator.SetTrigger("EnterScene");
        creditsTextAnimator.SetTrigger("EnterScene");
    }

    void CloseCredits()
    {
        isCreditsOpen = false;

        creditsHeaderAnimator.SetTrigger("ExitScene");
        creditsTextAnimator.SetTrigger("ExitScene");

        StartCoroutine(ElementsEnter());
    }

    public void Return()
    {
        if (isControlsOpen)
        {
            CloseControls();
        }
        else if (isCreditsOpen)
        {
            CloseCredits();
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
