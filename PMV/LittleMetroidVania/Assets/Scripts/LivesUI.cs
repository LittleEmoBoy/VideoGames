using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private float heartSize = 64f;

    private readonly List<Image> hearts = new List<Image>();

    public void UpdateLives(int currentLives, int maxLives)
    {
        while (hearts.Count < maxLives)
        {
            GameObject heartObj = new GameObject("Heart_" + (hearts.Count + 1), typeof(RectTransform), typeof(Image));
            heartObj.transform.SetParent(transform, false);

            RectTransform rect = heartObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(heartSize, heartSize);

            Image img = heartObj.GetComponent<Image>();
            img.preserveAspect = true;

            hearts.Add(img);
        }

        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < maxLives);
            hearts[i].sprite = i < currentLives ? fullHeartSprite : emptyHeartSprite;
        }
    }
}