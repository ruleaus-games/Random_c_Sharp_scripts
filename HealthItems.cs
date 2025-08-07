using UnityEngine;
public class HealthItems : MonoBehaviour
{
    public PlayerSkills skill;
    public void HealthKit()
    {
        skill._Health = skill._Health + 80;
        Debug.Log("Used Med Kit");
    }
    public void Bandage()
    {
        skill._Health = skill._Health + 15;
        Debug.Log("Used Bandage");
    }
}