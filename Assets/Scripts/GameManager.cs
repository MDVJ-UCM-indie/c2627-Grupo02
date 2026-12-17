    using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // [SerializeField] private LoopClock reloj;
    private LoopClock reloj;
    [SerializeField] private InputActionReference resetAction;
    [SerializeField] private int loopCount;
    
    //TODO: POCHEDUMBRE, TEMPORAL NO DEJAR
    public GameObject player;
    
    
    public static GameManager PersistentGameManager;
    
    
    public bool blockInteraction = false;   

    private void Awake()
    {
        //Patron Singleton
        if (PersistentGameManager == null)
        {
            PersistentGameManager = this;
            DontDestroyOnLoad(gameObject);
            SearchClock();
            
        }
        else
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        
        
    }

    private void OnEnable()
    {
        if (PersistentGameManager != this)
        {
            return;
        }
        
        resetAction.action.Enable();
        resetAction.action.performed += ResetGame;
        
        SceneManager.sceneLoaded += WhenLoadScene;
        
        Debug.Log("Enabled"+ GetEntityId());
        
        
    }

    private void OnDisable()
    {
        if (PersistentGameManager != this)
        {
            return;
        }
        
        reloj.OnTimerEnds -= SetLoopEnd;
        
        resetAction.action.Disable();
        resetAction.action.performed -= ResetGame;
        
        SceneManager.sceneLoaded -= WhenLoadScene;
        
        Debug.Log("Disable"+ GetEntityId());
        
    }

    private void SetLoopEnd()
    {
        print("Fin de loop");
        loopCount++;
    }

    private void WhenLoadScene(Scene escena, LoadSceneMode modo)
    {
        SearchClock();
    }

    private void SearchClock()
    {
        reloj = FindAnyObjectByType<LoopClock>();
        player = FindAnyObjectByType<ClickMovement>().gameObject;   //TODO: quitar esta chapuza

        if (reloj != null)
        {
            Debug.Log("Reloj encontrado en escena actual: "+ reloj.name);
            
            reloj.OnTimerEnds -= SetLoopEnd;
            reloj.OnTimerEnds += SetLoopEnd;
        }
        else
        {
            Debug.LogWarning("No se encontro reloj en la escena");
        }
    }

    private void ResetGame(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }
}
