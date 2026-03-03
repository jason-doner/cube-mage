using UnityEngine;

public class WaterMage : Mage // INHERITANCE
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start() // POLYMORPHISM
    {
        baseColor = Color.blue;
        base.Start();
    }
}
