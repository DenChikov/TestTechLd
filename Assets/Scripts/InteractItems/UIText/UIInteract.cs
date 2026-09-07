using UnityEngine;
using UnityEngine.UIElements;

public class UIInteract : MonoBehaviour
{
    private UIDocument document;

    private VisualElement prompt;
    private Label promptText;

    private VisualElement promptLock;
    private Label promptLockText;

    public static UIInteract InstanceUI { get; private set; }

    private void Awake()
    {
        if (InstanceUI != null && InstanceUI != this)
        {
            Destroy(gameObject);
            return;
        }

        InstanceUI = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        document = GetComponent<UIDocument>();
        var root = document.rootVisualElement;

        prompt = root.Q<VisualElement>("prompt");
        promptText = root.Q<Label>("prompt-text");

        promptLock = root.Q<VisualElement>("prompt-lock");
        promptLockText = root.Q<Label>("prompt-text-lock");

        UIHide();
        LockHide();
    }

    public void UIShow(string text)
    {
        promptText.text = text;
        prompt.style.display = DisplayStyle.Flex;
    }

    public void UIHide()
    {
        prompt.style.display = DisplayStyle.None;
    }

    public void LockShow(string text)
    {
        promptLockText.text = text;
        promptLock.style.display = DisplayStyle.Flex;
    }

    public void LockHide()
    {
        promptLock.style.display = DisplayStyle.None;
    }
}
