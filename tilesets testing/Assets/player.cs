using UnityEngine;
using UnityEngine.InputSystem;


public class player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector2 mouspos;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(Mouse.current.leftButton.wasPressedThisFrame){
            mouspos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        }

        Vector2 direction = (mouspos - (Vector2)transform.position);

        if(direction.magnitude >= 0.01f){
            transform.position += (Vector3)direction.normalized * 1f*Time.deltaTime;

        }

    }
}
