using UnityEngine;

[CreateAssetMenu]
public class SOPlayerSetup : ScriptableObject
{
    public SOstring soStringName;
    
    [Header("Movement Settings")]
    public Vector2 friction = new Vector2(.1f, 0);
    public float speed;
    public float sprint;

    [Header("Jump Settings")]
    public float forceJump;

    [Header("Animation Settings")]
    public string boolRun = "Run";
    public string triggerDeath = "Death";

    
}
