using UnityEngine;

public class BackgroundParalax : MonoBehaviour
{
    [SerializeField] private Vector2 parallaxEffectMultiplier = new Vector2(0.5f, 0.2f);
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private bool infiniteHorizontal = true;

    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        lastCameraPosition = cameraTransform.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            textureUnitSizeX = sr.sprite.bounds.size.x * transform.localScale.x;
        }
    }

    void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(
            deltaMovement.x * parallaxEffectMultiplier.x,
            deltaMovement.y * parallaxEffectMultiplier.y,
            0f
        );
        lastCameraPosition = cameraTransform.position;

        if (infiniteHorizontal && textureUnitSizeX > 0f)
        {
            if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
            {
                float offsetPositionX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
                transform.position = new Vector3(
                    cameraTransform.position.x - offsetPositionX,
                    transform.position.y,
                    transform.position.z
                );
            }
        }
    }
}