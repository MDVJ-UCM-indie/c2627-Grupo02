using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LoopClock reloj;
    [SerializeField] private InputActionReference resetAction;
    
    private void OnEnable()
    {
        reloj.OnTimerEnds += SetLoopEnd;
        
        resetAction.action.Enable();
        resetAction.action.performed += ResetGame;
    }

    private void OnDisable()
    {
        reloj.OnTimerEnds -= SetLoopEnd;
        resetAction.action.performed -= ResetGame;
    }

    private void SetLoopEnd()
    {
        print("Fin de loop");
    }

    private void ResetGame(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
