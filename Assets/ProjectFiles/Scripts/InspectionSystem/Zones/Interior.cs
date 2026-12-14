using UnityEngine;
using DG.Tweening;

public class Interior : Inspectable
{
    #region Variables

    [Space]
    [SerializeField] Transform roof;

    #endregion Variables

    #region Functions
    public override void Select(bool select)
    {
        EventsHandler.OnEnableInteriorControls?.Invoke(select);

        if (select)
        {
            roof.DOMoveY(25, 0.35f).SetEase(Ease.Linear).OnComplete(() =>
            {
                roof.gameObject.SetActive(false);
            });
        }

        base.Select(select);
    }

    #endregion Functions
}
