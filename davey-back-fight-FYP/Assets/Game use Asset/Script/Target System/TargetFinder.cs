using System.Collections.Generic;
using UnityEngine;

public class TargetFinder : MonoBehaviour
{
    public List<Target> targetList = new List<Target>();
    void Start()
    {
        targetList.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {

        //Target target = other.gameObject.GetComponent<Target>();
        //Debug.Log(target);

        if(other.gameObject.TryGetComponent<Target>(out Target target))
        if (!targetList.Contains(target))
        {
            target.isDetected();
            targetList.Add(target);
        }        

    }
    private void OnTriggerExit(Collider other)
    {
        //Target target = other.gameObject.GetComponent<Target>();

        if (other.gameObject.TryGetComponent<Target>(out Target target))
        {
            target.isNotDetected();
            targetList.Remove(target);
        }

    }
}
