using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Refs")]
    public UnityEngine.UI.Slider SliderPowerMeter;
    public CanvasGroup PowerMeterCanvasGroup;
    public UnityEngine.UI.Text TxtDistance;
    public UnityEngine.UI.Text TxtWallet;
    public UnityEngine.UI.Text TxtHighScore;

    [Header("Text Buttons upgrades")]
    public GameObject GroupUpgradeButtons;
    public UnityEngine.UI.Text TxtBtnPower;
    public UnityEngine.UI.Text TxtBtnGlide;
    public UnityEngine.UI.Text TxtBtnOffline;

    [Header("Endgame widget (Collection)")]
    public GameObject GroupRewards;
    public UnityEngine.UI.Text TxtBtnReward;
    public UnityEngine.UI.Text TxtBtnCollect;

    [Header("Widget Pop-up Offline")]
    public GameObject OfflinePopupPanel;
    public UnityEngine.UI.Text TxtOfflineEarnings;
    public UnityEngine.UI.Text TxtBtnCollectOffline;

    [Header("Plane Ref")]
    public PlaneController PlayerPlane;

    [Header("Player Level bar")]
    public UnityEngine.UI.Slider SliderPlayerLevel;
    public UnityEngine.UI.Text TxtLevelLabel;

    private bool _hasCheckedOffline = false;

    public float fadeDuration = 0.75f;
    private float _fadeTimer = 0f;
    private bool _isFadingOut = false;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerPlane == null) return;

        int currentLvl = PlayerPlane.GetPlayerLevel();
        float currentRecord = PlayerPlane.GetHighScore();
        float minDistForThisLvl = PlayerPlane.GetPreviousLevelTargetDistance();
        float maxDistForThisLvl = PlayerPlane.GetCurrentLevelTargetDistance();

        if (SliderPlayerLevel != null && TxtLevelLabel != null)
        {
            SliderPlayerLevel.minValue = minDistForThisLvl;
            SliderPlayerLevel.maxValue = maxDistForThisLvl;
            SliderPlayerLevel.value = currentRecord;

            TxtLevelLabel.text = $"Nivel {currentLvl} ({Mathf.RoundToInt(currentRecord)}m / {Mathf.RoundToInt(maxDistForThisLvl)}m)";
        }

        // 1. UI SEGÚN EL ESTADO DEL JUEGO
        switch (PlayerPlane.CurrentState)
        {
            case GameState.Idle:
                if (!_hasCheckedOffline)
                {
                    CheckAndShowOfflinePopup();
                    _hasCheckedOffline = true;
                }

                _isFadingOut = false;
                _fadeTimer = 0f;

                if (PowerMeterCanvasGroup != null)
                {
                    PowerMeterCanvasGroup.gameObject.SetActive(true);
                    PowerMeterCanvasGroup.alpha = 1f;
                }

                // Mostramos el slider y le inyectamos el valor del PingPong
                SliderPowerMeter.value = PlayerPlane.GetRawPower();
                TxtDistance.text = "Toca para lanzar";

                GroupUpgradeButtons.SetActive(true);
                GroupRewards.SetActive(false);
                break;

            case GameState.Flying:
                // Ocultamos el slider al volar
                if (!_isFadingOut)
                {
                    _isFadingOut = true;
                    _fadeTimer = 0f;
                }

                if (_fadeTimer < fadeDuration)
                {
                    _fadeTimer += Time.deltaTime;
                    if (PowerMeterCanvasGroup != null)
                    {
                        PowerMeterCanvasGroup.alpha = Mathf.Lerp(1f, 0f, _fadeTimer / fadeDuration);
                    }
                }
                else
                {
                    if (PowerMeterCanvasGroup != null && PowerMeterCanvasGroup.gameObject.activeSelf)
                    {
                        PowerMeterCanvasGroup.gameObject.SetActive(false);
                    }
                }
                TxtDistance.text = $"{Mathf.RoundToInt(PlayerPlane.GetDistance())} m";

                GroupUpgradeButtons.SetActive(false);
                GroupRewards.SetActive(false);
                break;

            case GameState.Landed:
                if (PowerMeterCanvasGroup != null) PowerMeterCanvasGroup.gameObject.SetActive(false);

                SliderPowerMeter.gameObject.SetActive(false);

                GroupUpgradeButtons.SetActive(false);
                GroupRewards.SetActive(true);

                bool clearBonusText = PlayerPrefs.GetInt("HasLevelUpBonus", 0) == 1;

                if (clearBonusText)
                {
                    TxtDistance.text = "? ¡NUEVO NIVEL ALCANZADO! ?";
                    TxtBtnReward.text = $"Has ganado: ${PlayerPlane.GetLastRewardEarned()}\n¡Y has subido de nivel! Revisa las mejoras disponibles.";
                    TxtBtnCollect.text = $"¡BONUS DE NIVEL DE PERSONAJE!\nHas ganado: ${PlayerPlane.GetLastRewardEarned()}\n¡Reclamar Súper Botín!";
                    PlayerPrefs.SetInt("HasLevelUpBonus", 0);
                }
                else
                {
                    TxtDistance.text = "¡Fin del vuelo!";
                    TxtBtnReward.text = $"Has ganado: ${PlayerPlane.GetLastRewardEarned()}\n";
                    TxtBtnCollect.text = $"Recoger ${PlayerPlane.GetLastRewardEarned()}\n";
                }
                break;
        }

        // 2. Update coins and high score (Always visible)
        TxtWallet.text = $"Monedas: {PlayerPlane.GetWallet()}";
        TxtHighScore.text = $"Récord: {Mathf.RoundToInt(PlayerPlane.GetHighScore())}m";

        // 3. Update texts of upgrade buttons
        TxtBtnPower.text = $"Potencia\nLvl {PlayerPlane.GetPowerLevel()}\n${PlayerPlane.GetCostPower()}";
        TxtBtnGlide.text = $"Planeo\nLvl {PlayerPlane.GetGlideLevel()}\n${PlayerPlane.GetCostGlide()}";
        TxtBtnOffline.text = $"Ganancias Offline\nLvl {PlayerPlane.GetOfflineLevel()}\n${PlayerPlane.GetCostOffline()}";
    }

    private void CheckAndShowOfflinePopup()
    {
        if (PlayerPlane == null && OfflinePopupPanel == null) return;

        int earnings = PlayerPlane.GetOfflineEarnings();

        if (earnings > 0)
        {
            // Update the text dynamically
            if (TxtOfflineEarnings != null && TxtBtnCollectOffline != null)
            {
                TxtOfflineEarnings.text = $"¡Bienvenido de vuelta!\nDurante tu tiempo fuera has obtenido:\n\n${earnings}";
                TxtBtnCollectOffline.text = $"Recoger ${earnings}\n";
            }

            // Activate the pop-up on the screen
            OfflinePopupPanel.SetActive(true);
        }
        else
        {
            // If have no passed enough time, we make sure it's closed
            OfflinePopupPanel.SetActive(false);
        }
    }

    public void OnOfflineClaimClicked()
    {
        if (PlayerPlane == null) return;

        // 1. Tell the controller to add the offline earnings to the persistences
        PlayerPlane.ClaimOfflineEarnings();

        // 2. Close the pop-up panel
        if (OfflinePopupPanel != null)
        {
            OfflinePopupPanel.SetActive(false);
        }
    }
}