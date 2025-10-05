using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine;
using Unity.VisualScripting;


public class SpawnButtonUI : MonoBehaviour
{
    public GameObject prefabToPlace; // assign in Inspector
    private Button button;
    public GridObject gridObjectManager;


    // Activates buttons.
    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        button = root.Q<Button>("Button"); // use the button's name
        button.clicked += OnClick;
    }


    // Deactivates buttons.
    void OnDisable()
    {
        button.clicked -= OnClick;
    }


    // Calls gridObjectManager.PickUpObject(prefabToPlace).
    private void OnClick() // Clicking the button spawns in and has the object in question follow the cursor
    {
        gridObjectManager.PickUpObject(prefabToPlace);
    }
}

