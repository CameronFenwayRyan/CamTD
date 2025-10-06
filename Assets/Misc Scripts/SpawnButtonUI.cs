using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine;
using Unity.VisualScripting;

public class SpawnButtonUI : MonoBehaviour
{
    [System.Serializable]
    public class ButtonPrefabMapping
    {
        public string buttonName;
        public GameObject prefab;
    }

    [SerializeField] private List<ButtonPrefabMapping> buttonMappings = new List<ButtonPrefabMapping>();
    [SerializeField] private GridObject gridObjectManager;

    private Dictionary<Button, GameObject> buttonPrefabDict = new Dictionary<Button, GameObject>();
    private UIDocument uiDocument;

    void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // Set up all buttons from mappings
        foreach (var mapping in buttonMappings)
        {
            Button button = root.Q<Button>(mapping.buttonName);
            if (button != null)
            {
                buttonPrefabDict[button] = mapping.prefab;
                button.clicked += () => OnButtonClick(mapping.prefab);
            }
            else
            {
                Debug.LogWarning($"Button '{mapping.buttonName}' not found in UI");
            }
        }
    }

    void OnDisable()
    {
        // Clean up all button listeners
        foreach (var button in buttonPrefabDict.Keys)
        {
            button.clicked -= () => OnButtonClick(buttonPrefabDict[button]);
        }
        buttonPrefabDict.Clear();
    }

    private void OnButtonClick(GameObject prefab)
    {
        if (prefab != null && gridObjectManager != null)
        {
            gridObjectManager.PickUpObject(prefab);
        }
    }
}