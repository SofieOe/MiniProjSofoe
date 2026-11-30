using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class CameraTriggers : MonoBehaviour
{
  [SerializeField] private CinemachineCamera cam;
  

  [SerializeField] private Vector3 boxSize;

  public BoxCollider box;
  public Rigidbody rb;

  private void Awake()
  {
    box = GetComponent<BoxCollider>();
    rb = GetComponent<Rigidbody>();
    box.isTrigger= true;
    box.size = boxSize;

    rb.isKinematic = true;
  }

  private void OnTriggerEnter(Collider other)
  {
    if (other.gameObject.CompareTag("Player"))
    {
      if(CameraSwitcher.ActiveCamera != cam) CameraSwitcher.SwitchCamera(cam);

      
    }
    else if (other.gameObject.CompareTag("Enemy"))
    {
        CameraSwitcher.ActiveCamera = null;
    }
    
  }

    
}

