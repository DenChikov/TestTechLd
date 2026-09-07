using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class ElevatorUI : MonoBehaviour
{
    public static ElevatorUI Instance { get; private set; }

    [SerializeField] private int maxFloors = 10;

    private ScrollView floors;
    private readonly List<Button> buttons = new List<Button>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        floors = GetComponent<UIDocument>().rootVisualElement.Q<ScrollView>("floors");
        Build();
        Hide();
    }

    private void Build()
    {
        floors.Clear();
        buttons.Clear();

        for (int i = 0; i <= maxFloors; i++)
        {
            Button btn = new Button { text = i.ToString() };
            btn.AddToClassList("floor-btn");
            floors.Add(btn);
            buttons.Add(btn);
        }
    }

    public void Show(int floorCount, Action<int> onFloorClicked)
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            int floor = i;
            Button btn = buttons[i];

            btn.style.display = floor <= floorCount ? DisplayStyle.Flex : DisplayStyle.None;
            btn.clickable = new Clickable(() => onFloorClicked(floor));
        }

        floors.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        floors.style.display = DisplayStyle.None;
    }
}
