using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class Inspectable : MonoBehaviour
{
    #region Variables

    [SerializeField] bool isDefault;
    [SerializeField] bool autoRotates;
    [SerializeField] Ease ease;

    [Space]
    [SerializeField] Transform camTarget;
    [SerializeField] GameObject section;
    [SerializeField] Transform scaleSection;
    [SerializeField] GameObject sectionHighlighter;

    #endregion Variables

    #region UnityMethods

    private void Start()
    {
        if (isDefault)
        {
            Select(true);
        }
    }

    #endregion UnityMethods

    #region Fuctions

    public virtual void Select(bool select)
    {
        section.SetActive(select);

        OnHoverEnter(false);
    }

    public virtual void OnHoverEnter(bool enter)
    {
        if (scaleSection == null) return;

        //Debug.Log($"On Hover Entered {enter}");

        float scale = enter ? 1.05f : 1f;

        if(sectionHighlighter != null) sectionHighlighter.SetActive(enter);

        scaleSection.transform.DOScale(scale, 0.3f).SetEase(ease);
    }

    public void ResetHighlight()
    {
        if (sectionHighlighter != null) sectionHighlighter.SetActive(false);

        scaleSection.transform.DOScale(1f, 0.3f).SetEase(ease);
    }

    #endregion Fuctions
}
