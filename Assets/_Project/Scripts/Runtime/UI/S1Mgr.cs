using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
public class S1Mgr : MonoBehaviour
{
    public Button btnMain;
    public Button btnRestart;
    public Button btnBackToMenu;
     
     
    void Start()
    {
        btnMain.onClick.AddListener(OnMainClick);
        btnRestart.onClick.AddListener(OnBtnRestartClick);
        btnBackToMenu.onClick.AddListener(OnMainClick);  //跟btnMain 同一個方法即可
    }
 
 
 
    void Update()
    {
         
    }
     
    private void OnBtnRestartClick()
    {
        SceneManager.LoadScene("S1"); 
    }
    private void OnMainClick()
    {
        SceneManager.LoadScene("S0");
    }
}