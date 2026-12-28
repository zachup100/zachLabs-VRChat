using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardScrollView : UdonSharpBehaviour
{
    public VerticalLayoutGroup layoutGroup;
    private RectTransform contentTransform;
    public GameObject content;
    public int scrollAmount = 128; 

    void Start() { contentTransform = content.GetComponent<RectTransform>(); }

    private void updateContentPosition(float amount)
    {
        Vector2 currentPosition = contentTransform.anchoredPosition;
        float maxScroll = Mathf.Clamp(getContentSize() - 1088, 0, 10000);
        Vector2 finalPosition = new Vector2(currentPosition.x, Mathf.Clamp(currentPosition.y + amount, 0, maxScroll));
        contentTransform.anchoredPosition = finalPosition;
    }

    private float getContentSize()
    {
        float offset = 0;
        if (layoutGroup != null) { offset = layoutGroup.spacing; }
        float newHeightSize = 0;
        foreach (Transform child in content.transform)
        {
            RectTransform rectTransform = child.GetComponent<RectTransform>();
            if (rectTransform != null && child.gameObject.activeSelf)
            {
                newHeightSize += rectTransform.sizeDelta.y + offset;
            }
        }

        return newHeightSize;
    }

    public void updateContentSize()
    {
        if (contentTransform != null)
        {
            float width = contentTransform.sizeDelta.x;
            contentTransform.sizeDelta = new Vector2(width, getContentSize());
        }
    }

    void OnEnable() { updateContentSize(); }
    public void scrollUp() { updateContentPosition(-scrollAmount); }
    public void scrollDown() { updateContentPosition(scrollAmount); }
    public void FocusTop() { updateContentPosition(-10000); }
    public void FocusBottom() { updateContentPosition(10000); }
}
