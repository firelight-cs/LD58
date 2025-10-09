using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI greenButterflyCountText;
    public TextMeshProUGUI yellowButterflyCountText;
    public TextMeshProUGUI redButterflyCountText;
    public TextMeshProUGUI blueButterflyCountText;
    public TextMeshProUGUI purpleButterflyCountText;
    public TextMeshProUGUI pinkButterflyCountText;

    private void OnEnable()
    {
        ButterflyNet.OnCountsChanged += UpdateUI;
    }

    private void OnDisable()
    {
        ButterflyNet.OnCountsChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (greenButterflyCountText != null)
            greenButterflyCountText.text = ButterflyNet.collectedGreenButterflies.ToString() +
                                           "/" + ButterflyNet.greenButterfliesToCollect.ToString();

        if (yellowButterflyCountText != null)
            yellowButterflyCountText.text = ButterflyNet.collectedYellowButterflies.ToString() + 
                                            "/" + ButterflyNet.yellowButterfliesToCollect.ToString();

        if (redButterflyCountText != null) 
            redButterflyCountText.text = ButterflyNet.collectedRedButterflies.ToString() + 
                                          "/" + ButterflyNet.redButterfliesToCollect.ToString();
        
        if (blueButterflyCountText != null) 
            blueButterflyCountText.text = ButterflyNet.collectedBlueButterflies.ToString() + 
                                           "/" + ButterflyNet.blueButterfliesToCollect.ToString();
        
        if (purpleButterflyCountText != null)
            purpleButterflyCountText.text = ButterflyNet.collectedPurpleButterflies.ToString() + 
                                             "/" + ButterflyNet.purpleButterfliesToCollect.ToString();
        
        if (pinkButterflyCountText != null)
            pinkButterflyCountText.text = ButterflyNet.collectedPinkButterflies.ToString() +
                                           "/" + ButterflyNet.pinkButterfliesToCollect.ToString();
    }
}
