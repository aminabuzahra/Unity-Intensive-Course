using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Lecture50
{
    public class UnityUIExamaples : MonoBehaviour
    {
        float fill = 20f;
        float x = 0;
        RectTransform rectTransform;
        public TextMeshProUGUI tmp;
        public Image image;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        void Update()
        {
            x += Time.deltaTime * 10;
            rectTransform.anchoredPosition = new Vector2(x, x);
            rectTransform.sizeDelta = new Vector2(x, x);
            fill -= Time.deltaTime;
            image.fillAmount = fill / 20;
            // image.color = Random.ColorHSV();
            tmp.text = "Abbas";
        }
    }
}
