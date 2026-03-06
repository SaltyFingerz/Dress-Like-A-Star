using UnityEngine;

public class TrophyScript : MonoBehaviour
{
   public RunwayManagerScript runwayManagerScript;

    public void Applause()
    {
        runwayManagerScript.PlayApplause();
    }


}
