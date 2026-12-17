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
        Debug.Log($"-{entered}- ({entered.Length}), -{expected}- ({expected.Length})");
        if (entered == expected)
        {
            Debug.Log("puerta desbloqueada");
            gameObject.SetActive(false);
            Open();
            GameManager.PersistentGameManager.blockInteraction = false;
        }
        else
        {
            Debug.Log("Contraseña incorrecta");
            currentInput = ""; 
            input.SetTextWithoutNotify(currentInput);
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

    private void Open()
    {
        isLocked = false;
        outline.OutlineColor = Color.green;
        gameObject.transform.parent.gameObject.SetActive(false);
    }

    public void InputNumber(int num)
    {
        Debug.Log("Antes: " + currentInput);
        Debug.Log(num);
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
        Debug.Log("Después: " + currentInput);
    }
    
    private void InputText(UnityEngine.Object o)
    {/*
        if (o != input) return;
        currentInput = input.text;
        if (currentInput.Length >= 4) return;
        if(currentInput.Length==4) Submit();
        Debug.Log(currentInput);*/
    }
}
