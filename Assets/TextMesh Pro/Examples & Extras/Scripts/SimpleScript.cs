using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public GameObject inventoryPanel;
    public RectTransform panelRect;
    public RectTransform content;
    public GameObject itemPrefab;

    [Header("Settings")]
    [Min(0)] public int itemCount = 20;
    public float maxPanelHeight = 500f;
    public float extraHeight = 20f;

    IEnumerator Start()
    {
        inventoryPanel.SetActive(true);
        Build();
        yield return null;
        Canvas.ForceUpdateCanvases();
        ResizePanel();
        inventoryPanel.SetActive(false);
    }


    public void Toggle()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    void Update()
    {
       
            Toggle();
    }

    [ContextMenu("Rebuild")]
    public void Build()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
            Destroy(content.GetChild(i).gameObject);

        for (int i = 0; i < itemCount; i++)
        {
            GameObject item = Instantiate(itemPrefab, content);
            item.name = "Item " + (i + 1);

            TMP_Text label = item.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = (i + 1).ToString();
        }
    }

    void ResizePanel()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        float wanted = content.rect.height + extraHeight;
        float height = Mathf.Min(wanted, maxPanelHeight);
        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

}