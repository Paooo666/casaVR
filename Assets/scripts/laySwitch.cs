using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class laySwitch : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] GameObject luz;
    //podemos agregar para q apague diferentes luces
    //[SerializeField] List<GameObject> lights;
    [SerializeField] InputAction lightSwitchAction = new InputAction();

    [Header("AudioFX")]
    [SerializeField] AudioSource playerAudio;
    [SerializeField] AudioClip fxAudioClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private bool jugadorCerca;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            jugadorCerca = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            jugadorCerca = false;
    }

    private void Update()
    {
        if (jugadorCerca && lightSwitchAction.WasPressedThisFrame())
            luz.SetActive(!luz.activeSelf);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") &&  lightSwitchAction.WasPressedThisFrame())
        {            
            luz.SetActive(!luz.activeSelf);

            /*para prender y apagar todas las luces del array
            foreach (GameObject l in lights)
            {
                l.SetActive(!l.active);
            }*/

            if (fxAudioClip != null) { 
                playerAudio.clip= fxAudioClip;
                playerAudio.Play();
            }

        }

    }

    
    private void OnEnable()
    {
        lightSwitchAction.Enable();
    }

    private void OnDisable()
    {
        lightSwitchAction.Disable();
    }

    // Update is called once per frame
    
}
