using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class Door : Interactable
{

    public string code = "1234";
    public bool isLocked;

    [SerializeField]
    private TextMeshProUGUI input;
    [SerializeField]
    private GameObject lockUI;
    
    public void Submit()
    {
        string entered = input.text.Replace("\u200B", "").Trim();
        string expected = code.Replace("\u200B", "").Trim();

        Debug.Log($"-{entered}- ({entered.Length}), -{expected}- ({expected.Length})");

        if (entered == expected)
        {
            Debug.Log("puerta desbloqueada");
            lockUI.SetActive(false);
            Open();
        }
        else
        {
            Debug.Log("Contraseña incorrecta");
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Interact()
    {
        if (isLocked)
        {
            AskCode();
        }
        else
        {
            Open();
        }
    }

    private void AskCode()
    {
        lockUI.SetActive(true);
    }

    private void Open()
    {
        isLocked = false;
        outline.OutlineColor = Color.green;
    }
}
