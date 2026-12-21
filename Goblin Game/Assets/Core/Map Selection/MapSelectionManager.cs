using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class MapOption
{
    public string DisplayName;
    public Sprite SplashSprite;
    public string SceneName;
}

public class MapSelectionManager : MonoBehaviour
{
    [SerializeField] CanvasGroup display;
    [SerializeField] MapOption[] options;
    [SerializeField] MapOptionButton buttonPrefab;
    [SerializeField] RectTransform buttonHolder;
    [SerializeField] Animated_Button selectButton;
    private List<MapOptionButton> buttons = new();
    private MapOption currentOption;

    public event Action<MapOption> OnMapSelectionLockedIn;


    void Start()
    {
        Initialize();
        Hide();
    }

    void OnDisable()
    {
        OnMapSelectionLockedIn = null;
    }

    public void Initialize()
    {
        DestroyAllButtons();

        foreach(var option in options)
        {
            MapOptionButton button = Instantiate(buttonPrefab, buttonHolder);
            button.Initialize(option, SelectMapOption);
            buttons.Add(button);
        }

        SelectMapOption(options.First());

        selectButton.onButtonPressedAction += LockInSelection;
    }

    private void SelectMapOption(MapOption option)
    {
        currentOption = option;

        foreach(var button in buttons)
        {
            if(button.Option == option)
                button.OnSelect();
            else
                button.OffSelect();
        }
    }

    private void LockInSelection()
    {
        OnMapSelectionLockedIn?.Invoke(currentOption);
        Hide();
    }

    private void DestroyAllButtons()
    {
        foreach(var button in buttons)
            Destroy(button.gameObject);
        buttons.Clear();
    }

    public void Show()
    {
        display.TurnOn();
    }

    public void Hide()
    {
        display.TurnOff();
    }
}
