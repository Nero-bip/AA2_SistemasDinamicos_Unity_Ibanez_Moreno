using UnityEngine;

public class Wind : MonoBehaviour
{
    public GameObject brush;
    public float WindRadius;
    public float WindEffectTime;
    public float WindSpeed;
    public float WindDirectionRotation;
    public float WindStrength;
    public float InteractionStrength;
    public float Turbulence;
    public float WindIntensity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Shader.SetGlobalVector("_BrushPosition", brush.transform.position);
        Shader.SetGlobalFloat("_WindRadius", WindRadius);
        Shader.SetGlobalFloat("_WindEffectTime", WindEffectTime);
        Shader.SetGlobalFloat("_WindSpeed", WindSpeed);
        Shader.SetGlobalFloat("_WindDirectionRotation", WindDirectionRotation);
        Shader.SetGlobalFloat("_WindStrength", WindStrength);
        Shader.SetGlobalFloat("_InteractionStrength", InteractionStrength);
        Shader.SetGlobalFloat("_Turbulence", Turbulence);
        Shader.SetGlobalFloat("_WindIntensity", WindIntensity);
        Shader.SetGlobalFloat("_BrushRadius", brush.radius);


    }
}

