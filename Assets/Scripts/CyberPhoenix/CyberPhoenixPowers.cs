// Assets/Scripts/CyberPhoenix/CyberPhoenixPowers.cs
using UnityEngine;

/// <summary>
/// Small helper that contains parameterized VFX and references for the CyberPhoenix hero.
/// Not strictly required if you wire references directly in the CyberPhoenixController.
/// </summary>
public class CyberPhoenixPowers : MonoBehaviour
{
    public GameObject fireballPrefab;
    public Transform firePoint;
    public GameObject wingVFX;
    public GameObject dashTrailPrefab;
    public GameObject rebirthExplosionPrefab;
}
