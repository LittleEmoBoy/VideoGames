using UnityEngine;

public class BackgroundParalax : MonoBehaviour
{

    public float parallaxEffectMultiplier;
    public Transform cameraTransform;
    private Vector3 lastCameraPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 newPos = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(newPos.x * parallaxEffectMultiplier, newPos.y * parallaxEffectMultiplier, 0);
        lastCameraPosition = cameraTransform.position;
    }
    // Update is called once per frame

}
