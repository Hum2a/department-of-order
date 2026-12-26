using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

public static class Setup
{
    public static void Packages()
    {
        var request = Client.AddAndRemove(new[] {"com.unity.test-framework@1.9.0", "com.unity.modules.audio", "com.unity.modules.physics", "com.unity.modules.particlesystem", "com.unity.modules.screencapture", "com.unity.modules.imageconversion", "com.unity.modules.jsonserialize"},
            new[] {"com.unity.ide.rider", "com.unity.ide.visualstudio", "com.unity.collab-proxy"});
        EditorApplication.update += () =>
        {
            if (!request.IsCompleted) return;
            if (request.Status == StatusCode.Failure) Debug.LogError(request.Error.message);
            EditorApplication.Exit(request.Status == StatusCode.Success ? 0 : 1);
        };
    }
}
