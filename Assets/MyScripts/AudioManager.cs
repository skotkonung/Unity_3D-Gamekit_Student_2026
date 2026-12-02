using System.Collections;
using System.Collections.Generic;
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

    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    private VCA vcaVariable;
    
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
        vcaVariable = RuntimeManager.GetVCA("vca:/Master");
        vcaDictionary.Add("Master", vcaVariable);
    }

    // Update is called once per frame
    void Update()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            
        }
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
