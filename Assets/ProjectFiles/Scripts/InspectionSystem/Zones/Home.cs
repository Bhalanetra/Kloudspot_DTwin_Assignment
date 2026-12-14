using UnityEngine;
using DG.Tweening;

public class Home : Inspectable
{
    #region Variables

    [Space]
    [SerializeField] Transform roof;

    #endregion Variables

    #region Functions
    public override void Select(bool select)
    {
        EventsHandler.OnEnableHomeControls(select);

        if(select && !roof.gameObject.activeSelf)
        {
            roof.gameObject.SetActive(true);
            roof.DOMoveY(0, 0.35f).SetEase(Ease.Linear);
        }

        base.Select(select);
    }

    #endregion Functions
}
