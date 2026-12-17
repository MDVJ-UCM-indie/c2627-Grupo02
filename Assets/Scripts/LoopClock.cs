using UnityEngine;

public class LoopClock : MonoBehaviour
{
    [Header("Parametros")] 
    [SerializeField] private int horaInicioLoop;
    [SerializeField] private int horaFinalLoop;
    [SerializeField] private int horaExplosion;
    [SerializeField] private float duracionTotalMin;

    private float totalTime;
    private float factorConversion;
    private int lastMinute;
    private bool timeIsRunning;

    public event System.Action OnTimerEnds;
    
    void Start()
    {
        totalTime = horaInicioLoop * 3600;
        timeIsRunning = true;
        lastMinute = -1;
        factorConversion = duracionTotalMin * 60 / ((horaFinalLoop - horaInicioLoop) * 3600);
    }

    void Update()
    {
        UpdateTime();
    }

    private void UpdateTime()
    {
        if (timeIsRunning)
        {
            totalTime += (Time.deltaTime / factorConversion);
        
            int horas = Mathf.FloorToInt(totalTime / 3600f);
            int minutos = Mathf.FloorToInt((totalTime % 3600f) / 60f);
            int segundos = Mathf.FloorToInt(totalTime % 60f);
            
            if (horas < horaFinalLoop && lastMinute != minutos)
            {
                lastMinute = minutos;
                // Debug.Log(string.Format("{0:00}:{1:00}:{2:00}", horas, minutos, segundos));
            }
            else if (horas >= horaFinalLoop)
            {
                timeIsRunning = false;
                OnTimerEnds?.Invoke();
            }
        }
    }
}
