using UnityEngine;

public class SubMenu : MonoBehaviour
{
    public GameObject subMenuPanel;

    public void ToggleSubMenu()
    {
        subMenuPanel.SetActive(!subMenuPanel.activeSelf);
    }
}
