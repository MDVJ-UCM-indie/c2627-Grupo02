using TMPro;
using UnityEngine;

public class Door:MonoBehaviour
{
    private Interactable inter;
    public string code = "1234";
    public bool isLocked;


    private Outline outline;
    [SerializeField]
    private TMP_InputField input;

    public string currentInput = "";

    private void Awake()
    {
        inter = GetComponentInParent<Interactable>();
        inter.InteractWithEntity += Interact;
        input.onValidateInput = (text, index, ch) => char.IsDigit(ch) ? ch : '\0';
        outline = inter.outline;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    void OnTyped(string code)
    {
        currentInput = code;
        if(code.Length==4)Submit();
    }

    private void OnEnable()
    {
        
        input.onValueChanged.AddListener(OnTyped);
    }
    private void OnDisable()
        {
            input.onValueChanged.RemoveListener(OnTyped);
        }

    private void OnDestroy()
    {
        inter.InteractWithEntity -= Interact;
    }

    public void Submit()
    {
        string entered = currentInput.Replace("\u200B", "").Trim();
        string expected = code.Replace("\u200B", "").Trim();
        if (entered == expected)
        {
            StartCoroutine(Open());
        }
        else
        {
            StartCoroutine(Reject());
        }
    }
    
    protected void Interact()
    {
        if (isLocked)
        {
            GameManager.PersistentGameManager.blockInteraction = true;
            AskCode();
        }
        else
        {
            Open();
        }
    }

    private void AskCode()
    {
        currentInput = "";
        input.SetTextWithoutNotify(currentInput);
        gameObject.SetActive(true);
        input.ActivateInputField();
    }

    private System.Collections.IEnumerator Open()
    {
        input.interactable = false;
        input.targetGraphic.color = Color.lightGreen;
        input.SetTextWithoutNotify("Correcto");
            
        yield return new WaitForSeconds(2f);
        
        GameManager.PersistentGameManager.blockInteraction = false;
        
        isLocked = false;
        outline.OutlineColor = Color.green;
        gameObject.transform.parent.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
    
    private System.Collections.IEnumerator Reject()
    {
        currentInput = ""; 
        input.SetTextWithoutNotify("Error");
        input.targetGraphic.color = Color.pink;
        input.interactable = false;
            
        yield return new WaitForSeconds(2f);

        input.interactable = true;
        input.SetTextWithoutNotify("");
        input.targetGraphic.color = Color.white;
    }

    public void InputNumber(int num)
    {
        input.targetGraphic.color = Color.white;
        if (num == -1)
        {
            if (currentInput.Length == 0) return;
            currentInput = currentInput.Substring(0,currentInput.Length - 1);
            input.SetTextWithoutNotify(currentInput);
            return;
        }
        if (currentInput.Length >= 4) return;
        currentInput += num;
        input.SetTextWithoutNotify(currentInput);
        if(currentInput.Length==4) Submit();
    }

    public void Return()
    {
        GameManager.PersistentGameManager.blockInteraction = false;
        gameObject.SetActive(false);
    }
}
