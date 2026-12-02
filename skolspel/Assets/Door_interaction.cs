using UnityEngine;
using UnityEngine.InputSystem;

public class Door_interaction : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    
    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if(input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance:3f, mask))
        {
            Destroy(hit.transform.gameObject);
            Debug.Log("Träff");
        }
        

    }
}
