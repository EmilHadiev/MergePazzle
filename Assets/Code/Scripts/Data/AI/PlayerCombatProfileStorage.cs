using UnityEngine;

[CreateAssetMenu(
    menuName = "Data/AI/" + nameof(PlayerCombatProfileStorage),
    fileName = nameof(PlayerCombatProfileStorage))]
public class PlayerCombatProfileStorage : ScriptableObject
{
    [SerializeField]
    private PlayerCombatProfileData _savedProfile =
        new PlayerCombatProfileData();

    public PlayerCombatProfileData Load()
    {
        if (_savedProfile == null)
            _savedProfile = new PlayerCombatProfileData();

        // TODO: здесь позже загрузить _savedProfile из реального сохранения.
        Debug.Log($"[AI] Player profile loaded from SO storage: {_savedProfile}");

        return _savedProfile;
    }

    public void Save(PlayerCombatProfileData profile)
    {
        if (profile == null)
            return;

        _savedProfile = profile;

        // TODO: здесь позже сохранить _savedProfile в реальное хранилище.
        Debug.Log($"[AI] Player profile saved to SO storage: {_savedProfile}");
    }
}
