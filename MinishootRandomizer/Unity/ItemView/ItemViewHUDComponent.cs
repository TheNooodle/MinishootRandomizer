using UnityEngine;

namespace MinishootRandomizer;

public class ItemViewHUDComponent : MonoBehaviour
{
    private Item _item;
    private int _requiredItemCount = 1;

    private CanvasRenderer _canvasRenderer;

    void Start()
    {
        _canvasRenderer = GetComponent<CanvasRenderer>();
    }

    void Update()
    {
        if (_item == null)
        {
            return;
        }

        int itemCount = _item.GetOwnedQuantity();
        if (itemCount >= _requiredItemCount)
        {
            _canvasRenderer.SetColor(Color.white);
        }
        else
        {
            _canvasRenderer.SetColor(Color.black);
        }
    }

    public void SetItem(Item item, int? requiredItemCount = null)
    {
        _item = item;
        _requiredItemCount = requiredItemCount ?? 1;
    }
}
