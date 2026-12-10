using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GameplayUI : MonoBehaviour
{
    public TextMeshProUGUI textScore;  // Text -> TextMeshProUGUI
    public TextMeshProUGUI textTimeRemaing;
    public Image ImgLife0;
    public Image ImgLife1;
    public Image ImgLife2;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textScore.text = GameManager.Instance.player.score.ToString();
        textTimeRemaing.text = GameManager.Instance.currentLevel.getRemainingTimeFormatted();

        ImgLife0.enabled = GameManager.Instance.player.lives >= 1;
        ImgLife1.enabled = GameManager.Instance.player.lives >= 2;
        ImgLife2.enabled = GameManager.Instance.player.lives >= 3;
    }
}
