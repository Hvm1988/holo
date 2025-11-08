using UnityEngine;

public static class MultiDisplayBoot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ActivateAllDisplays()
    {
        // Display[0] luôn bật
        for (int i = 1; i < Display.displays.Length; i++)
        {
            // Tuỳ chọn: truyền độ phân giải/refresh riêng mỗi màn hình
            // Display.displays[i].Activate(1920, 1080, 60);
            Display.displays[i].Activate();
        }

        // Debug kiểm tra khi build: ghi log số lượng màn hình hệ thống thấy
        Debug.Log($"Displays detected: {Display.displays.Length}");
    }
}
