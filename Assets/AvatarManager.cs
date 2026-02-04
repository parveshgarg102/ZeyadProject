using UnityEngine;
using UnityEngine.SceneManagement;

public class AvatarManager : MonoBehaviour
{

    public GameObject maleCharacter;
    public GameObject femaleCharacter;
    
    public void MaleSelection()
    {
        maleCharacter.SetActive(true);
        femaleCharacter.SetActive(false);
    }

    public void FeMaleSelection()
    {
        maleCharacter.SetActive(false);
        femaleCharacter.SetActive(true);
    }

    public void Save()
    {
        SceneManager.LoadScene("Colleage");
    }
}
