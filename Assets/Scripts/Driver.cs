using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using TMPro;
public class Driver : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float delayDestroy = 0.5f;

    [SerializeField] TMP_Text boostText;

    bool hasPackage = false;
    SpriteRenderer thuaHuy;
   void Start()
   {
      boostText.gameObject.SetActive(false);
    }
   private void OnCollisionEnter2D(Collision2D other)
   {
      currentSpeed = regularSpeed;
      boostText.gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D other) {
      if (other.tag == "Speed")
      {
         currentSpeed = boostSpeed;
         boostText.gameObject.SetActive(true);
         Destroy(other.gameObject, delayDestroy);
       }
      if (other.CompareTag("Pakage") && !hasPackage)
      {
         Debug.Log("Picked up package");
         hasPackage = true;
         GetComponent<ParticleSystem>().Play();
         Destroy(other.gameObject, delayDestroy);
       }
      if (other.CompareTag("Customer") && hasPackage)
      {
         Debug.Log("Shiped package");
         hasPackage = false;
         GetComponent<ParticleSystem>().Stop();
         Destroy(other.gameObject, delayDestroy);
      }
    }
   
    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
         move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
         move = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
         steer = 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
         steer = -1f;
        }
        float moveAmount = move * currentSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;
        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    } 
}
