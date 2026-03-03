using UnityEngine;

public class EarthMage : Mage // INHERITANCE
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start() // POLYMORPHISM
    {
        baseColor = Color.green;
        base.Start();
    }
}
