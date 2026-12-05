using UnityEngine;

[CreateAssetMenu(menuName = "Game/Build Info")]
public sealed class BuildInfo : ScriptableObject
{
    [SerializeField] string buildDate;
    [SerializeField] string gitHash;

    public string BuildDate => buildDate;
    public string GitHash => gitHash;
}
