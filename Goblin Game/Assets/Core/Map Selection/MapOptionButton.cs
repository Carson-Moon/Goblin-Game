using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapOptionButton : MonoBehaviour
{
    [SerializeField] Animated_Button button;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] Image splashImage;
    [SerializeField] CanvasGroup selectGlow;

    private MapOption option;
    public MapOption Option => option;


    public void Initialize(MapOption option, Action<MapOption> onClicked)
    {
        this.option = option;
        button.onButtonPressedAction += () => onClicked?.Invoke(this.option);
        titleText.text = this.option.DisplayName;
        splashImage.sprite = this.option.SplashSprite;
    }

    public void OnSelect()
    {
        selectGlow.alpha = 1;
    }

    public void OffSelect()
    {
        selectGlow.alpha = 0;
    }
}
