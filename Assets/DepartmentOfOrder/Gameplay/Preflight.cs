using UnityEngine;
public class Preflight : MonoBehaviour
{
    void Update()
    {
        if (Time.frameCount < 60) return;
        Debug.Log("DOO preflight frame 60 " + SystemInfo.graphicsDeviceName + " " + UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name);
        Application.Quit();
    }
}
