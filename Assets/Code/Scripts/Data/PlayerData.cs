using UnityEngine;

[CreateAssetMenu(menuName = "Data/" + nameof(PlayerData) , fileName = nameof(PlayerData))]
public class PlayerData : ScriptableObject
{
    public int Coins;
    public int Gems;
}