using UnityEngine;
using System.Collections;

public class achievementpopup : MonoBehaviour
{
    public RectTransform panel;
    public float slideSpeed = 800f;

    Vector2 hiddenPos;
    Vector2 visiblePos;

    void Start()
    {
        visiblePos = panel.anchoredPosition;
        hiddenPos = visiblePos + new Vector2(400, 0);

        panel.anchoredPosition = hiddenPos;
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        // Slide in
        while (Vector2.Distance(panel.anchoredPosition, visiblePos) > 0.1f)
        {
            panel.anchoredPosition = Vector2.MoveTowards(
                panel.anchoredPosition,
                visiblePos,
                slideSpeed * Time.deltaTime
            );
            yield return null;
        }

        yield return new WaitForSeconds(2f);

        // Slide out
        while (Vector2.Distance(panel.anchoredPosition, hiddenPos) > 0.1f)
        {
            panel.anchoredPosition = Vector2.MoveTowards(
                panel.anchoredPosition,
                hiddenPos,
                slideSpeed * Time.deltaTime
            );
            yield return null;
        }
    }
}
