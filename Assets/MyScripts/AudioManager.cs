using System.Collections;
using FMOD.Studio;
using FMODUnity;
using NUnit.Framework;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    private bool inCombat = false;
    public EventReference combatRef;
    private EventInstance combatInstance;
    
    private Coroutine combatCoroutine;
    public float combatTime;

    //Ser till att audiomanager inte förstörs vid scene transitions
    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if((instance == null) || (instance != this))
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        combatInstance = RuntimeManager.CreateInstance(combatRef);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Combat()
    {
        if (!inCombat)
        {
            inCombat = true;
            combatInstance.start();
            combatCoroutine = StartCoroutine(CombatCoroutine(combatTime));
        }
        else
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatCoroutine(combatTime));
        }
    }

    private IEnumerator CombatCoroutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
}
