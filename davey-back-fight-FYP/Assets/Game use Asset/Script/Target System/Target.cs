using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] Material detectedMaterial;
    [SerializeField] Material notDetectedMaterial;

    [SerializeField] MeshRenderer meshRenderer;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void isDetected()
    {
        meshRenderer.material = detectedMaterial;


    }
    public void isNotDetected()
    {
        meshRenderer.material = notDetectedMaterial;


    }
}
